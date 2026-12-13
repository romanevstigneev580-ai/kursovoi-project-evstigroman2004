using Avalonia.Controls;
using Avalonia.Interactivity;
using AvaloniaSchool.Services;

namespace AvaloniaSchool.Views;

public partial class LoginWindow : Window
{
    private API _api = new API();

    public LoginWindow()
    {
        InitializeComponent();
    }

    private async void OnLoginClick(object? sender, RoutedEventArgs e)
    {
        string login = LoginTextBox.Text ?? "";
        string password = PasswordTextBox.Text ?? "";

        if (login == "" || password == "")
        {
            ErrorTextBlock.Text = "Обязательное поле";
            ErrorTextBlock.IsVisible = true;
            return;
        }

        var teacher = await _api.Login(login, password);

        if (teacher != null)
        {
            var mainWindow = new MainWindow(teacher.TeacherId, teacher.FullName, teacher.Role);
            mainWindow.Show();
            Close();
        }
        else
        {
            ErrorTextBlock.Text = "Неверный логин или пароль";
            ErrorTextBlock.IsVisible = true;
        }
    }
}