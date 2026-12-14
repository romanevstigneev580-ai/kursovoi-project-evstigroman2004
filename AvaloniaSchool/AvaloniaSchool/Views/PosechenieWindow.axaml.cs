using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using AvaloniaSchool.Models;
using AvaloniaSchool.Services;

namespace AvaloniaSchool.Views;

public partial class PosechenieWindow : Window
{
    private API _api = new API();
    private int _teacherId;

    public PosechenieWindow(int teacherId)
    {
        InitializeComponent();
        _teacherId = teacherId;
        LoadLessons();
    }
    private async void LoadLessons()
    {
        try
        {
            var lessons = await _api.GetLessonsAsync(_teacherId);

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
            LessonsComboBox.ItemsSource = new List<string> { "Ошибка загрузки расписания" };
            LessonsComboBox.IsEnabled = false;
        }
    }
    
    private async void LoadStudents(int classId)
    {
        try
        {
            var students = await _api.GetStudentsAsync(classId);

            if (students != null && students.Count > 0)
            {
                StudentsComboBox.ItemsSource = students;
                StudentsComboBox.IsEnabled = true;
            }
            else
            {
                StudentsComboBox.ItemsSource = new List<string> { "Ученики не найдены" };
                StudentsComboBox.IsEnabled = false;
            }
        }
        catch
        {
            StudentsComboBox.ItemsSource = new List<string> { "Ошибка загрузки" };
            StudentsComboBox.IsEnabled = false;
        }
    }
    
    private void LessonsComboBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        var lesson = LessonsComboBox.SelectedItem as LessonResponse;
        if (lesson != null)
        {
            LoadStudents(lesson.ClassesId);
        }
    }

    private async void OnMarkClick(object? sender, RoutedEventArgs e)
    {
        var lesson = LessonsComboBox.SelectedItem as LessonResponse;
        if (lesson == null)
        {
            ResultTextBlock.Text = "Выберите урок";
            ResultTextBlock.Foreground = Brushes.Red;
            ResultTextBlock.IsVisible = true;
            return;
        }
        
        var student = StudentsComboBox.SelectedItem as StudentResponse;
        if (student == null)
        {
            ResultTextBlock.Text = "Выберите ученика";
            ResultTextBlock.Foreground = Brushes.Red;
            ResultTextBlock.IsVisible = true;
            return;
        }
        
        string? status = (StatusComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
        if (string.IsNullOrEmpty(status))
        {
            ResultTextBlock.Text = "Выберите статус";
            ResultTextBlock.Foreground = Brushes.Red;
            ResultTextBlock.IsVisible = true;
            return;
        }
        
        bool success = await _api.PosechenieAsync(lesson.LessonsId, student.StudentsId, status);

        if (success)
        {
            ResultTextBlock.Text = $"Отмечено: {student.StudentsLastname} {student.StudentsFirstname} — {status}";
            ResultTextBlock.Foreground = Brushes.Green;
        }
        else
        {
            ResultTextBlock.Text = "Ошибка сохранения";
            ResultTextBlock.Foreground = Brushes.Red;
        }
        ResultTextBlock.IsVisible = true;
    }
}