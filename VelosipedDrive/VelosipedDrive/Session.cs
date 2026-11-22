using VelosipedDrive.Models;

namespace VelosipedDrive;

/// <summary>
/// Данные текущего сеанса работы пользователя.
/// </summary>
public static class Session
{
    /// <summary>Текущий авторизованный пользователь; null — гость.</summary>
    public static User? CurrentUser { get; set; }

    /// <summary>Признак работы в режиме гостя.</summary>
    public static bool IsGuest => CurrentUser == null;
}
