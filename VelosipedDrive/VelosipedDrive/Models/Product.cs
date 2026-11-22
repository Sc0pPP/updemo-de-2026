namespace VelosipedDrive.Models;

/// <summary>Товар, хранящийся в базе данных.</summary>
public class Product
{
    /// <summary>Идентификатор товара.</summary>
    public int Id { get; set; }

    /// <summary>Наименование товара.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Описание товара.</summary>
    public string? Description { get; set; }

    /// <summary>Путь к фотографии товара; null — выводится картинка-заглушка.</summary>
    public string? Photo { get; set; }

    /// <summary>Цена товара без учёта скидки.</summary>
    public decimal Price { get; set; }

    /// <summary>Действующая скидка, проценты (0–100).</summary>
    public int Discount { get; set; }

    /// <summary>Количество на складе.</summary>
    public int Stock { get; set; }

    /// <summary>Идентификатор категории.</summary>
    public int CategoryId { get; set; }

    /// <summary>Название категории.</summary>
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>Идентификатор поставщика.</summary>
    public int SupplierId { get; set; }

    /// <summary>Название поставщика.</summary>
    public string SupplierName { get; set; } = string.Empty;

    /// <summary>Идентификатор производителя.</summary>
    public int ManufacturerId { get; set; }

    /// <summary>Название производителя.</summary>
    public string ManufacturerName { get; set; } = string.Empty;

    /// <summary>Идентификатор единицы измерения.</summary>
    public int UnitId { get; set; }

    /// <summary>Название единицы измерения.</summary>
    public string UnitName { get; set; } = string.Empty;

    /// <summary>Итоговая цена с учётом действующей скидки.</summary>
    public decimal FinalPrice => Price * (1 - Discount / 100m);

    /// <summary>Признак наличия скидки у товара.</summary>
    public bool HasDiscount => Discount > 0;

    /// <summary>
    /// Признак большой скидки: превышает порог руководства по стилю
    /// (более 15%).
    /// </summary>
    public bool HasBigDiscount => Discount > Theme.BigDiscountThreshold;

    /// <summary>
    /// Проверяет вхождение поискового запроса в любое текстовое поле товара.
    /// </summary>
    /// <param name="query">Поисковый запрос.</param>
    public bool MatchesSearch(string query)
    {
        string[] fields =
        {
            Name, CategoryName, Description ?? string.Empty,
            ManufacturerName, SupplierName, UnitName
        };
        return fields.Any(f => f.Contains(query, StringComparison.CurrentCultureIgnoreCase));
    }
}
