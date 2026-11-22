namespace VelosipedDrive.Models;

/// <summary>Позиция состава заказа.</summary>
public class OrderItem
{
    /// <summary>Идентификатор заказа.</summary>
    public int OrderId { get; set; }

    /// <summary>Идентификатор товара.</summary>
    public int ProductId { get; set; }

    /// <summary>Наименование товара.</summary>
    public string ProductName { get; set; } = string.Empty;

    /// <summary>Количество товара в заказе.</summary>
    public int Count { get; set; }
}
