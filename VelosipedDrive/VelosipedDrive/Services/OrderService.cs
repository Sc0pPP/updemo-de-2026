using System.Data;
using System.Data.SqlClient;
using VelosipedDrive.Models;

namespace VelosipedDrive.Services;

/// <summary>
/// Операции чтения и изменения данных о заказах.
/// </summary>
public static class OrderService
{
    private const string SelectSql = @"
        SELECT o.IDOrder, o.OrderDate, o.OrderDeliveryDate,
               o.IDPickupPoint, p.Address, o.IDUser,
               ISNULL(u.UserSurname + ' ' + u.UserName +
                      ISNULL(' ' + u.UserPatronymic, ''), '') AS UserFullName,
               o.OrderCode, o.IDStatus, s.StatusName
        FROM [Order] o
        INNER JOIN PickupPoint p ON p.IDPickupPoint = o.IDPickupPoint
        INNER JOIN OrderStatus s ON s.IDStatus = o.IDStatus
        LEFT JOIN [User] u        ON u.IDUser = o.IDUser";

    /// <summary>Возвращает все заказы вместе с составом.</summary>
    public static List<Order> GetAll()
    {
        List<Order> orders = new List<Order>();
        using SqlConnection connection = Database.CreateConnection();
        using SqlCommand command = new SqlCommand(SelectSql, connection);
        connection.Open();
        using SqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            orders.Add(ReadOrder(reader));
        }
        foreach (Order order in orders)
        {
            order.Items.AddRange(GetItems(order.Id));
        }
        return orders;
    }

    /// <summary>Возвращает заказ по идентификатору.</summary>
    public static Order? GetById(int id)
    {
        using SqlConnection connection = Database.CreateConnection();
        using SqlCommand command = new SqlCommand(SelectSql + " WHERE o.IDOrder = @Id;", connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        connection.Open();
        using SqlDataReader reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }
        Order order = ReadOrder(reader);
        order.Items.AddRange(GetItems(id));
        return order;
    }

    private static Order ReadOrder(SqlDataReader reader)
    {
        return new Order
        {
            Id = reader.GetInt32(0),
            OrderDate = reader.GetDateTime(1),
            DeliveryDate = reader.GetDateTime(2),
            PickupPointId = reader.GetInt32(3),
            PickupPointAddress = reader.GetString(4),
            UserId = reader.IsDBNull(5) ? null : reader.GetInt32(5),
            UserFullName = reader.GetString(6),
            Code = reader.GetInt32(7),
            StatusId = reader.GetInt32(8),
            StatusName = reader.GetString(9)
        };
    }

    private static List<OrderItem> GetItems(int orderId)
    {
        const string sql = @"
            SELECT op.IDOrder, op.IDProduct, p.ProductName, op.ProductCount
            FROM OrderProduct op
            INNER JOIN Product p ON p.ProductID = op.IDProduct
            WHERE op.IDOrder = @Id;";
        List<OrderItem> items = new List<OrderItem>();
        using SqlConnection connection = Database.CreateConnection();
        using SqlCommand command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = orderId;
        connection.Open();
        using SqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new OrderItem
            {
                OrderId = reader.GetInt32(0),
                ProductId = reader.GetInt32(1),
                ProductName = reader.GetString(2),
                Count = reader.GetInt32(3)
            });
        }
        return items;
    }

    /// <summary>Добавляет новый заказ вместе с составом.</summary>
    /// <returns>Идентификатор созданного заказа.</returns>
    public static int Insert(Order order)
    {
        const string sql = @"
            INSERT INTO [Order] (OrderDate, OrderDeliveryDate, IDPickupPoint,
                                 IDUser, OrderCode, IDStatus)
            VALUES (@OrderDate, @DeliveryDate, @PickupPointId,
                    @UserId, @Code, @StatusId);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";
        using SqlConnection connection = Database.CreateConnection();
        connection.Open();
        using SqlTransaction transaction = connection.BeginTransaction();
        try
        {
            using SqlCommand command = new SqlCommand(sql, connection, transaction);
            FillParameters(command, order);
            int id = (int)command.ExecuteScalar();
            SaveItems(connection, transaction, id, order.Items);
            transaction.Commit();
            return id;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    /// <summary>Обновляет данные существующего заказа вместе с составом.</summary>
    public static void Update(Order order)
    {
        const string sql = @"
            UPDATE [Order]
            SET OrderDate = @OrderDate, OrderDeliveryDate = @DeliveryDate,
                IDPickupPoint = @PickupPointId, IDUser = @UserId,
                OrderCode = @Code, IDStatus = @StatusId
            WHERE IDOrder = @Id;";
        using SqlConnection connection = Database.CreateConnection();
        connection.Open();
        using SqlTransaction transaction = connection.BeginTransaction();
        try
        {
            using SqlCommand command = new SqlCommand(sql, connection, transaction);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = order.Id;
            FillParameters(command, order);
            command.ExecuteNonQuery();
            using SqlCommand clear = new SqlCommand(
                "DELETE FROM OrderProduct WHERE IDOrder = @Id;", connection, transaction);
            clear.Parameters.Add("@Id", SqlDbType.Int).Value = order.Id;
            clear.ExecuteNonQuery();
            SaveItems(connection, transaction, order.Id, order.Items);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static void FillParameters(SqlCommand command, Order order)
    {
        command.Parameters.Add("@OrderDate", SqlDbType.Date).Value = order.OrderDate.Date;
        command.Parameters.Add("@DeliveryDate", SqlDbType.Date).Value = order.DeliveryDate.Date;
        command.Parameters.Add("@PickupPointId", SqlDbType.Int).Value = order.PickupPointId;
        command.Parameters.Add("@UserId", SqlDbType.Int).Value =
            (object?)order.UserId ?? DBNull.Value;
        command.Parameters.Add("@Code", SqlDbType.Int).Value = order.Code;
        command.Parameters.Add("@StatusId", SqlDbType.Int).Value = order.StatusId;
    }

    private static void SaveItems(SqlConnection connection, SqlTransaction transaction,
                                  int orderId, List<OrderItem> items)
    {
        const string sql = @"
            INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount)
            VALUES (@OrderId, @ProductId, @Count);";
        foreach (OrderItem item in items)
        {
            using SqlCommand command = new SqlCommand(sql, connection, transaction);
            command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
            command.Parameters.Add("@Count", SqlDbType.Int).Value = item.Count;
            command.ExecuteNonQuery();
        }
    }

    /// <summary>Удаляет заказ вместе с составом.</summary>
    public static void Delete(int orderId)
    {
        using SqlConnection connection = Database.CreateConnection();
        connection.Open();
        using SqlTransaction transaction = connection.BeginTransaction();
        try
        {
            using SqlCommand clear = new SqlCommand(
                "DELETE FROM OrderProduct WHERE IDOrder = @Id;", connection, transaction);
            clear.Parameters.Add("@Id", SqlDbType.Int).Value = orderId;
            clear.ExecuteNonQuery();
            using SqlCommand command = new SqlCommand(
                "DELETE FROM [Order] WHERE IDOrder = @Id;", connection, transaction);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = orderId;
            command.ExecuteNonQuery();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    /// <summary>Возвращает следующий свободный код для получения заказа.</summary>
    public static int GetNextCode()
    {
        const string sql = "SELECT ISNULL(MAX(OrderCode), 900) + 1 FROM [Order];";
        using SqlConnection connection = Database.CreateConnection();
        using SqlCommand command = new SqlCommand(sql, connection);
        connection.Open();
        return (int)command.ExecuteScalar();
    }
}
