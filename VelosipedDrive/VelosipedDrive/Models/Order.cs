namespace VelosipedDrive.Models;

/// <summary>Заказ пользователя.</summary>
public class Order
{
    /// <summary>Идентификатор заказа.</summary>
    public int Id { get; set; }

    /// <summary>Дата оформления заказа.</summary>
    public DateTime OrderDate { get; set; }

    /// <summary>Дата выдачи заказа.</summary>
    public DateTime DeliveryDate { get; set; }

    /// <summary>Идентификатор пункта выдачи.</summary>
    public int PickupPointId { get; set; }

    /// <summary>Адрес пункта выдачи.</summary>
    public string PickupPointAddress { get; set; } = string.Empty;

    /// <summary>Идентификатор авторизированного клиента; null — клиент не указан.</summary>
    public int? UserId { get; set; }

    /// <summary>ФИО авторизированного клиента.</summary>
    public string UserFullName { get; set; } = string.Empty;

    /// <summary>Код для получения заказа.</summary>
    public int Code { get; set; }

    /// <summary>Идентификатор статуса заказа.</summary>
    public int StatusId { get; set; }

    /// <summary>Название статуса заказа.</summary>
    public string StatusName { get; set; } = string.Empty;

    /// <summary>Позиции состава заказа.</summary>
    public List<OrderItem> Items { get; set; } = new();

    /// <summary>Состав заказа строкой: «ID товара, количество, ...».</summary>
    public string Composition => string.Join(", ",
        Items.SelectMany(i => new[] { i.ProductId.ToString(), i.Count.ToString() }));
}
