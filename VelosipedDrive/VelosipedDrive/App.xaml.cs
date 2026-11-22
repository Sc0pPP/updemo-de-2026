using System.Windows;
using System.Windows.Threading;

namespace VelosipedDrive;

/// <summary>
/// Точка входа приложения. Глобальный обработчик необработанных
/// исключений предотвращает аварийное завершение работы программы.
/// </summary>
public partial class App : Application
{
    /// <summary>Запускает приложение и подключает глобальный обработчик ошибок.</summary>
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += OnDispatcherUnhandledException;
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        MessageBox.Show(
            "Произошла непредвиденная ошибка: " + e.Exception.Message +
            "\nПриложение продолжит работу. Повторите действие или обратитесь к администратору.",
            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }
}
