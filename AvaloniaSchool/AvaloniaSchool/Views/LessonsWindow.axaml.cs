using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using AvaloniaSchool.Models;
using AvaloniaSchool.Services;

namespace AvaloniaSchool.Views;

public partial class LessonsWindow : Window
{
    private int _teacherId;
    private API _api = new API();

    public LessonsWindow(int teacherId)
    {
        InitializeComponent();
        _teacherId = teacherId;
        TitleText.Text = "Расписание учителя #" + _teacherId;
    }

    private async void OnLoadLessonClick(object? sender, RoutedEventArgs e)
    {
        var lessons = await _api.GetLessonsAsync(_teacherId);
        
        if (lessons != null && lessons.Count > 0)
        {
            LessonsListBox.ItemsSource = lessons;
        }
        else
        {
            var emptyList = new List<LessonResponse>();
            emptyList.Add(new LessonResponse { SubjectsTitle = "Уроки не найдены" });
            LessonsListBox.ItemsSource = emptyList;
        }
    }
}