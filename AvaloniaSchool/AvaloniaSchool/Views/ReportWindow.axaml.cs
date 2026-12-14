using Avalonia.Controls;
using Avalonia.Interactivity;
using AvaloniaSchool.Models;
using AvaloniaSchool.Services;
using System.Collections.Generic;

namespace AvaloniaSchool.Views;

public partial class ReportWindow : Window
{
    private API _api = new API();

    public ReportWindow()
    {
        InitializeComponent();
        LoadAllLessons();
    }

    private async void LoadAllLessons()
    {
        try
        {
            var lessons = await _api.GetAllLessonsAsync();
            if (lessons != null && lessons.Count > 0)
            {
                LessonsComboBox.ItemsSource = lessons;
                LessonsComboBox.SelectedIndex = 0;
            }
            else
            {
                LessonsComboBox.ItemsSource = new List<string> { "Уроки не найдены" };
                LessonsComboBox.IsEnabled = false;
            }
        }
        catch
        {
            LessonsComboBox.ItemsSource = new List<string> { "Ошибка загрузки" };
            LessonsComboBox.IsEnabled = false;
        }
    }
    
    private async void OnGenerateReportClick(object? sender, RoutedEventArgs e)
    {
        var lesson = LessonsComboBox.SelectedItem as LessonResponse;
        if (lesson == null)
        {
            ResultTextBlock.Text = "Выберите урок";
            ResultTextBlock.IsVisible = true;
            return;
        }

        var students = await _api.ReportAsync(lesson.LessonsId);
        if (students != null && students.Count > 0)
        {
            ReportListBox.ItemsSource = students;
            ResultTextBlock.IsVisible = false;
        }
        else
        {
            ResultTextBlock.Text = "Данные не найдены";
            ResultTextBlock.IsVisible = true;
        }
    }
}