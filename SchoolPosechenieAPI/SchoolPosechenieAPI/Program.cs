using Microsoft.EntityFrameworkCore;
using SchoolPosechenieAPI.Models;
using SchoolPosechenieAPI.Requests;
using SchoolPosechenieAPI.Responses;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<SchoolDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddOpenApi();

var app = builder.Build();
app.MapOpenApi();

app.MapPost("/api/auth/login", async (LoginRequest request, SchoolDbContext db) =>
{
    var teacher = await db.Teachers
        .Include(t => t.Roles)
        .FirstOrDefaultAsync(t => 
            t.TeachersLogin == request.Login && 
            t.TeachersPassword == request.Password);

    if (teacher == null)
        return Results.Unauthorized();

    return Results.Ok(new LoginResponse(
        teacher.TeachersId,
        $"{teacher.TeachersLastname} {teacher.TeachersFirstname}",
        teacher.Roles?.RolesName ?? "unknown"
    ));
});
app.MapGet("/api/lessons/teacher/{teacherId}", async (int teacherId, SchoolDbContext db) =>
{
    var lessons = await db.Lessons.Where(l => l.TeachersId == teacherId).Select(l => new LessonResponse(
            l.LessonsId,
            l.LessonsDate,
            l.LessonsStartTime,
            l.Subjects.SubjectsTitle,
            l.Classes.ClassesName
        ))
        .ToListAsync();
    return Results.Ok(lessons);
});

app.MapPost("/api/posechenie", async (PosechenieRequests requests, SchoolDbContext db) =>
{
    string[] statuspose = {"+", "Н", "О", "Б", "У" };
    if (!statuspose.Contains(requests.Status))
    {
        return Results.BadRequest(new { message = "Нет такого статуса" });
    }

    var existing = await db.Posechenies.FirstOrDefaultAsync(l =>
        l.LessonsId == requests.LessonsId &&
        l.StudentsId == requests.StudentsId);
    if (existing != null)
    {
        existing.Status = requests.Status;
    }
    else
    {
        var posechenie = new Posechenie
        {
            LessonsId = requests.LessonsId,
            StudentsId = requests.StudentsId,
            Status = requests.Status
        };
        db.Posechenies.Add(posechenie);
    }

    await db.SaveChangesAsync();
    return Results.Ok(new { message = "Отмечена" });
});

app.MapGet("/api/posechenie/report/{lessonId}", async (int lessonId, SchoolDbContext db) =>
{
    var report = await db.Posechenies
        .Where(p => p.LessonsId == lessonId)
        .Include(p => p.Students)
        .Select(p => new
        {
            StudentId = p.StudentsId,
            LastName = p.Students.StudentsLastname,
            FirstName = p.Students.StudentsFirstname,
            Status = p.Status
        })
        .ToListAsync();

    return Results.Ok(report);
});

app.Run();