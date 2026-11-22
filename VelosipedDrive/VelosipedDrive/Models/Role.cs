namespace VelosipedDrive.Models;

/// <summary>Роль пользователя системы.</summary>
public class Role
{
    /// <summary>Идентификатор роли.</summary>
    public int Id { get; set; }

    /// <summary>Название роли.</summary>
    public string Name { get; set; } = string.Empty;
}
