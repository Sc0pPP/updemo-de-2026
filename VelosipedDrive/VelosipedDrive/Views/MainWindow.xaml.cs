using System.Windows;
using VelosipedDrive.Models;
using VelosipedDrive.Services;

namespace VelosipedDrive.Views;

/// <summary>
/// Окно входа — первое окно, которое видит пользователь.
/// Позволяет авторизоваться по данным из базы или войти как гость.
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>Создаёт окно входа и устанавливает фокус в поле логина.</summary>
    public MainWindow()
    {
        InitializeComponent();
        txtLogin.Focus();
    }

    private void BtnLogin_Click(object sender, RoutedEventArgs e)
    {
        string login = txtLogin.Text.Trim();
        string password = txtPassword.Password;
        if (login.Length == 0 || password.Length == 0)
        {
            MessageBox.Show("Введите логин и пароль. Оба поля обязательны для входа.",
                "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        User? user;
        try
        {
            user = UserService.Authenticate(login, password);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось подключиться к базе данных.\n" +
                "Проверьте, что сервер MS SQL Server запущен, база данных создана " +
                "скриптом db/schema.sql, а строка подключения в App.config указана верно.\n" +
                "Подробности: " + ex.Message,
                "Ошибка подключения", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        if (user == null)
        {
            MessageBox.Show("Пользователь с таким логином и паролем не найден.\n" +
                "Проверьте правильность ввода учётных данных и повторите попытку.",
                "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
            txtPassword.Clear();
            return;
        }
        Session.CurrentUser = user;
        OpenCatalog();
    }

    private void BtnGuest_Click(object sender, RoutedEventArgs e)
    {
        Session.CurrentUser = null;
        OpenCatalog();
    }

    private void OpenCatalog()
    {
        CatalogWindow catalog = new CatalogWindow();
        catalog.Closed += (s, args) =>
        {
            Session.CurrentUser = null;
            txtPassword.Clear();
            Show();
            Activate();
        };
        catalog.Show();
        Hide();
    }
}
