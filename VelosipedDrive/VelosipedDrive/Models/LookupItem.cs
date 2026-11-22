namespace VelosipedDrive.Models;

/// <summary>Элемент справочника (категория, поставщик, единица измерения и т.п.).</summary>
public class LookupItem
{
    /// <summary>Идентификатор элемента.</summary>
    public int Id { get; set; }

    /// <summary>Название элемента.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Представление элемента в списках.</summary>
    public override string ToString() => Name;
}
