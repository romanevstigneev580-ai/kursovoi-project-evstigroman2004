using System;

namespace AvaloniaSchool.Models;

public class LessonResponse
{
    public int LessonsId { get; set; }
    public DateOnly LessonsDate { get; set; }
    public TimeOnly LessonsStartTime { get; set; }
    public string SubjectsTitle { get; set; } = "";
    public string ClassesName { get; set; } = "";
    public int ClassesId { get; set; } 
}