using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AvaloniaSchool.Views;

public partial class MainWindow : Window
{
    private int _teacherId;
    private string _role;

    public MainWindow(int teacherId, string fullName, string role)
    {
        InitializeComponent();
        _teacherId = teacherId;
        _role = role;
        
        WelcomeText.Text = "Добро пожаловать, " + fullName + "!";
        RoleText.Text = "Роль: " + role;

        // Показываем кнопку отчёта только админу
        if (ReportButton != null)
        {
            ReportButton.IsVisible = (role == "admin");
        }
    }

    private void OnLessonsClick(object? sender, RoutedEventArgs e)
    {
        new LessonsWindow(_teacherId).Show();
    }

    private void OnPosechenieClick(object? sender, RoutedEventArgs e)
    {
        new PosechenieWindow().Show();
    }

    private void OnReportClick(object? sender, RoutedEventArgs e)
    {
        new ReportWindow().Show();
    }

    private void OnLogoutClick(object? sender, RoutedEventArgs e)
    {
        new LoginWindow().Show();
        Close();
    }
}