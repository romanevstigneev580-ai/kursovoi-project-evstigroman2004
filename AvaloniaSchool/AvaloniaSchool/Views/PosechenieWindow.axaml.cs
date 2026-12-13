using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using AvaloniaSchool.Services;

namespace AvaloniaSchool.Views;

public partial class PosechenieWindow : Window
{
    private API _api = new API();

    public PosechenieWindow()
    {
        InitializeComponent();
    }

    private async void OnMarkClick(object? sender, RoutedEventArgs e)
    {
        if (!int.TryParse(LessonIdTextBox.Text, out int lessonId) ||
            !int.TryParse(StudentIdTextBox.Text, out int studentId))
        {
            ResultTextBlock.Text = "ID урока и учащегося должны быть числами!";
            ResultTextBlock.Foreground = Brushes.Red;
            ResultTextBlock.IsVisible = true;
            return;
        }
        
        string? status = (StatusComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
        if (status == null || status == "")
        {
            ResultTextBlock.Text = "Выберите статус";
            ResultTextBlock.Foreground = Brushes.Red;
            ResultTextBlock.IsVisible = true;
            return;
        }
        
        bool success = await _api.PosechenieAsync(lessonId, studentId, status);

        if (success)
        {
            ResultTextBlock.Text = "Посещаемость отмечена";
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