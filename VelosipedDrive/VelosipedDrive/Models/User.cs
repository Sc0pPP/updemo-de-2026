namespace VelosipedDrive.Models;

/// <summary>Пользователь информационной системы.</summary>
public class User
{
    /// <summary>Идентификатор пользователя.</summary>
    public int Id { get; set; }

    /// <summary>Идентификатор роли.</summary>
    public int RoleId { get; set; }

    /// <summary>Название роли.</summary>
    public string RoleName { get; set; } = string.Empty;

    /// <summary>Фамилия.</summary>
    public string Surname { get; set; } = string.Empty;

    /// <summary>Имя.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Отчество.</summary>
    public string? Patronymic { get; set; }

    /// <summary>Логин (адрес электронной почты).</summary>
    public string Login { get; set; } = string.Empty;

    /// <summary>Пароль.</summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>ФИО полностью.</summary>
    public string FullName
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Patronymic))
            {
                return Surname + " " + Name;
            }
            return Surname + " " + Name + " " + Patronymic;
        }
    }
}
