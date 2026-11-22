using System.Data;
using System.Data.SqlClient;
using VelosipedDrive.Models;

namespace VelosipedDrive.Services;

/// <summary>
/// Операции чтения и изменения данных о товарах.
/// </summary>
public static class ProductService
{
    private const string SelectSql = @"
        SELECT p.ProductID, p.ProductName, p.ProductDescription, p.ProductPhoto,
               p.ProductPrice, p.CurrentDiscount, p.QuantityInStock,
               p.IDCategory, c.CategoryName, p.IDSupplier, s.SupplierName,
               p.IDManufacturer, m.ManufacturerName, p.IDUnit, u.UnitName
        FROM Product p
        INNER JOIN Category c    ON c.IDCategory = p.IDCategory
        INNER JOIN Supplier s    ON s.IDSupplier = p.IDSupplier
        INNER JOIN Manufacturer m ON m.IDManufacturer = p.IDManufacturer
        INNER JOIN Unit u        ON u.IDUnit = p.IDUnit";

    private static Product ReadProduct(SqlDataReader reader)
    {
        return new Product
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Description = reader.IsDBNull(2) ? null : reader.GetString(2),
            Photo = reader.IsDBNull(3) ? null : reader.GetString(3),
            Price = reader.GetDecimal(4),
            Discount = reader.GetByte(5),
            Stock = reader.GetInt32(6),
            CategoryId = reader.GetInt32(7),
            CategoryName = reader.GetString(8),
            SupplierId = reader.GetInt32(9),
            SupplierName = reader.GetString(10),
            ManufacturerId = reader.GetInt32(11),
            ManufacturerName = reader.GetString(12),
            UnitId = reader.GetInt32(13),
            UnitName = reader.GetString(14)
        };
    }

    /// <summary>Возвращает все товары из базы данных.</summary>
    public static List<Product> GetAll()
    {
        List<Product> products = new List<Product>();
        using SqlConnection connection = Database.CreateConnection();
        using SqlCommand command = new SqlCommand(SelectSql, connection);
        connection.Open();
        using SqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            products.Add(ReadProduct(reader));
        }
        return products;
    }

    /// <summary>Возвращает товар по идентификатору.</summary>
    public static Product? GetById(int id)
    {
        using SqlConnection connection = Database.CreateConnection();
        using SqlCommand command = new SqlCommand(SelectSql + " WHERE p.ProductID = @Id;", connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        connection.Open();
        using SqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? ReadProduct(reader) : null;
    }

    /// <summary>Добавляет новый товар; идентификатор вычисляется автоматически.</summary>
    /// <returns>Идентификатор созданного товара.</returns>
    public static int Insert(Product product)
    {
        const string sql = @"
            INSERT INTO Product (ProductName, ProductDescription, ProductPhoto,
                                 ProductPrice, CurrentDiscount, QuantityInStock,
                                 IDUnit, IDCategory, IDSupplier, IDManufacturer)
            VALUES (@Name, @Description, @Photo, @Price, @Discount, @Stock,
                    @UnitId, @CategoryId, @SupplierId, @ManufacturerId);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";
        using SqlConnection connection = Database.CreateConnection();
        using SqlCommand command = new SqlCommand(sql, connection);
        FillParameters(command, product);
        connection.Open();
        return (int)command.ExecuteScalar();
    }

    /// <summary>Обновляет данные существующего товара.</summary>
    public static void Update(Product product)
    {
        const string sql = @"
            UPDATE Product
            SET ProductName = @Name, ProductDescription = @Description,
                ProductPhoto = @Photo, ProductPrice = @Price,
                CurrentDiscount = @Discount, QuantityInStock = @Stock,
                IDUnit = @UnitId, IDCategory = @CategoryId,
                IDSupplier = @SupplierId, IDManufacturer = @ManufacturerId
            WHERE ProductID = @Id;";
        using SqlConnection connection = Database.CreateConnection();
        using SqlCommand command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = product.Id;
        FillParameters(command, product);
        connection.Open();
        command.ExecuteNonQuery();
    }

    private static void FillParameters(SqlCommand command, Product product)
    {
        command.Parameters.Add("@Name", SqlDbType.NVarChar, 250).Value = product.Name;
        command.Parameters.Add("@Description", SqlDbType.NVarChar).Value =
            (object?)product.Description ?? DBNull.Value;
        command.Parameters.Add("@Photo", SqlDbType.NVarChar, 255).Value =
            (object?)product.Photo ?? DBNull.Value;
        command.Parameters.Add("@Price", SqlDbType.Decimal).Value = product.Price;
        command.Parameters.Add("@Discount", SqlDbType.TinyInt).Value = product.Discount;
        command.Parameters.Add("@Stock", SqlDbType.Int).Value = product.Stock;
        command.Parameters.Add("@UnitId", SqlDbType.Int).Value = product.UnitId;
        command.Parameters.Add("@CategoryId", SqlDbType.Int).Value = product.CategoryId;
        command.Parameters.Add("@SupplierId", SqlDbType.Int).Value = product.SupplierId;
        command.Parameters.Add("@ManufacturerId", SqlDbType.Int).Value = product.ManufacturerId;
    }

    /// <summary>Проверяет, присутствует ли товар хотя бы в одном заказе.</summary>
    public static bool IsInOrder(int productId)
    {
        const string sql = "SELECT COUNT(*) FROM OrderProduct WHERE IDProduct = @Id;";
        using SqlConnection connection = Database.CreateConnection();
        using SqlCommand command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = productId;
        connection.Open();
        return (int)command.ExecuteScalar() > 0;
    }

    /// <summary>Удаляет товар из базы данных.</summary>
    public static void Delete(int productId)
    {
        const string sql = "DELETE FROM Product WHERE ProductID = @Id;";
        using SqlConnection connection = Database.CreateConnection();
        using SqlCommand command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = productId;
        connection.Open();
        command.ExecuteNonQuery();
    }
}
