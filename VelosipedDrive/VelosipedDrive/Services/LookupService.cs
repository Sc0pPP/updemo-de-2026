using System.Data.SqlClient;
using VelosipedDrive.Models;

namespace VelosipedDrive.Services;

/// <summary>
/// Загрузка справочников (категории, поставщики, единицы измерения,
/// статусы заказов, пункты выдачи).
/// </summary>
public static class LookupService
{
    /// <summary>Возвращает список категорий товаров.</summary>
    public static List<LookupItem> GetCategories() => Query("SELECT IDCategory, CategoryName FROM Category");

    /// <summary>Возвращает список поставщиков.</summary>
    public static List<LookupItem> GetSuppliers() => Query("SELECT IDSupplier, SupplierName FROM Supplier");

    /// <summary>Возвращает список единиц измерения.</summary>
    public static List<LookupItem> GetUnits() => Query("SELECT IDUnit, UnitName FROM Unit");

    /// <summary>Возвращает список статусов заказов.</summary>
    public static List<LookupItem> GetOrderStatuses() => Query("SELECT IDStatus, StatusName FROM OrderStatus");

    /// <summary>Возвращает список пунктов выдачи с полными адресами.</summary>
    public static List<LookupItem> GetPickupPoints() =>
        Query("SELECT IDPickupPoint, Address FROM PickupPoint");

    private static List<LookupItem> Query(string sql)
    {
        List<LookupItem> items = new List<LookupItem>();
        using SqlConnection connection = Database.CreateConnection();
        using SqlCommand command = new SqlCommand(sql, connection);
        connection.Open();
        using SqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new LookupItem { Id = reader.GetInt32(0), Name = reader.GetString(1) });
        }
        return items;
    }
}
