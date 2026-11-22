using System.Configuration;
using System.Data.SqlClient;

namespace VelosipedDrive.Services;

/// <summary>
/// Предоставляет строку подключения к базе данных MS SQL Server.
/// </summary>
public static class Database
{
    /// <summary>Строка подключения из файла конфигурации App.config.</summary>
    public static string ConnectionString =>
        ConfigurationManager.ConnectionStrings["Default"].ConnectionString;

    /// <summary>Создаёт новое подключение к базе данных.</summary>
    public static SqlConnection CreateConnection() => new SqlConnection(ConnectionString);
}
