using Avalonia.Controls;
using Avalonia.Interactivity;
using AvaloniaSchool.Models;
using AvaloniaSchool.Services;
using System.Collections.Generic;

namespace AvaloniaSchool.Views;

public partial class ReportWindow : Window
{
    private readonly API _api = new API();

    public ReportWindow()
    {
        InitializeComponent();
    }

    private async void OnGenerateReportClick(object? sender, RoutedEventArgs e)
    {
        if (!int.TryParse(LessonIdTextBox.Text, out int lessonId))
        {
            return;
        }

        var report = await _api.GetReportAsync(lessonId);
        
        if (report != null && report.Count > 0)
        {
            ReportListBox.ItemsSource = report;
        }
        else
        {
            var emptyList = new List<ReportResponse>();
            emptyList.Add(new ReportResponse { LastName = "Нет данных", FirstName = "", Status = "" });
            ReportListBox.ItemsSource = emptyList;
        }
    }
}