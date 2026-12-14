using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using AvaloniaSchool.Models;

namespace AvaloniaSchool.Services;

public class API
{
    private HttpClient _client;
    private string apiUrl = "http://localhost:5144";

    public API()
    {
        _client = new HttpClient();
        _client.BaseAddress = new Uri(apiUrl);
    }

    public async Task<LoginResponse?> Login(string login, string password)
    {
        var request = new LoginRequest { Login = login, Password = password };
        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        
        var response = await _client.PostAsync("/api/auth/login", content);
        
        if (response.IsSuccessStatusCode)
        {
            var responseJson = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<LoginResponse>(responseJson, options);
        }
        return null;
    }

    public async Task<List<LessonResponse>?> GetLessonsAsync(int teacherId)
    {
        try
        {
            var response = await _client.GetAsync($"/api/lessons/teacher/{teacherId}");
            
            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<LessonResponse>>(json, options);
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> PosechenieAsync(int lessonId, int studentId, string status)
    {
        var request = new PosechenieRequest 
        { 
            LessonsId = lessonId, 
            StudentsId = studentId, 
            Status = status 
        };
        
        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        
        var response = await _client.PostAsync("/api/posechenie", content);
        return response.IsSuccessStatusCode;
    }

    public async Task<List<ReportResponse>?> GetReportAsync(int lessonId)
    {
        try
        {
            var response = await _client.GetAsync($"/api/posechenie/report/{lessonId}");
            
            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<ReportResponse>>(json, options);
        }
        catch
        {
            return null;
        }
    }
    public async Task<List<StudentResponse>?> GetStudentsAsync(int classId)
    {
        try
        {
            var response = await _client.GetAsync($"/api/students/class/{classId}");
            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<StudentResponse>>(json, options);
        }
        catch
        {
            return null;
        }
    }
    public async Task<List<LessonResponse>?> GetAllLessonsAsync()
    {
        try
        {
            var response = await _client.GetAsync("/api/lessons/all");
            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<LessonResponse>>(json, options);
        }
        catch
        {
            return null;
        }
    }
    public async Task<List<StudentResponse>?> ReportAsync(int lessonId)
    {
        try
        {
            var response = await _client.GetAsync($"/api/posechenie/report/{lessonId}");
            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<StudentResponse>>(json, options);
        }
        catch
        {
            return null;
        }
    }
}