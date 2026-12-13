using System.Text.Json.Serialization;

namespace AvaloniaSchool.Models;

public class LoginResponse
{
    [JsonPropertyName("TeachersId")]
    public int TeacherId { get; set; }
    
    public string FullName { get; set; } = "";
    public string Role { get; set; } = "";
}