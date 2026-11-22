using System.Data;
using System.Data.SqlClient;
using VelosipedDrive.Models;

namespace VelosipedDrive.Services;

/// <summary>
/// Операции авторизации пользователей.
/// </summary>
public static class UserService
{
    /// <summary>
    /// Ищет пользователя с указанными логином и паролем.
    /// </summary>
    /// <param name="login">Логин пользователя.</param>
    /// <param name="password">Пароль пользователя.</param>
    /// <returns>Найденный пользователь или null.</returns>
    public static User? Authenticate(string login, string password)
    {
        const string sql = @"
            SELECT u.IDUser, u.IDRole, r.RoleName, u.UserSurname, u.UserName,
                   u.UserPatronymic, u.Login, u.[Password]
            FROM [User] u
            INNER JOIN Role r ON r.IDRole = u.IDRole
            WHERE u.Login = @Login AND u.[Password] = @Password;";
        using SqlConnection connection = Database.CreateConnection();
        using SqlCommand command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Login", SqlDbType.NVarChar, 100).Value = login;
        command.Parameters.Add("@Password", SqlDbType.NVarChar, 50).Value = password;
        connection.Open();
        using SqlDataReader reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }
        return new User
        {
            Id = reader.GetInt32(0),
            RoleId = reader.GetInt32(1),
            RoleName = reader.GetString(2),
            Surname = reader.GetString(3),
            Name = reader.GetString(4),
            Patronymic = reader.IsDBNull(5) ? null : reader.GetString(5),
            Login = reader.GetString(6),
            Password = reader.GetString(7)
        };
    }
}
