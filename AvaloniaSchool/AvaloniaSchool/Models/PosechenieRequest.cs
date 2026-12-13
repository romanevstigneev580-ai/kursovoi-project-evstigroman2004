namespace AvaloniaSchool.Models;

public class PosechenieRequest
{
    public int LessonsId { get; set; }
    public int StudentsId { get; set; }
    public string Status { get; set; } = "";
}