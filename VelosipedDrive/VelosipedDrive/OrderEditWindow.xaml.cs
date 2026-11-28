using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;


namespace VelosipedDrive;

/// <summary>
/// Окно добавления нового заказа (orderId = 0) или редактирования
/// существующего. Доступно только администратору.
/// </summary>
public partial class OrderEditWindow : Window
{
    private readonly int _orderId;

    public OrderEditWindow(int orderId)
    {
        InitializeComponent();
        _orderId = orderId;
        FillLookups();
        if (orderId == 0)
        {
            Title = "Добавление заказа — ООО «ВелосипедДрайв»";
            rowId.Visibility = Visibility.Collapsed;
            dpOrderDate.SelectedDate = DateTime.Today;
            dpDeliveryDate.SelectedDate = DateTime.Today.AddDays(3);
            txtCode.Text = GetNextCode().ToString(); // код вычисляется +1 к максимальному
        }
        else
        {
            Title = "Редактирование заказа — ООО «ВелосипедДрайв»";
            LoadOrder();
        }
    }

    private void FillLookups()
    {
        try
        {
            using SqlConnection connection = new SqlConnection(App.ConnectionString);
            using SqlDataAdapter adapter = new SqlDataAdapter(
                "SELECT IDStatus, StatusName FROM OrderStatus; " +
                "SELECT IDPickupPoint, Address FROM PickupPoint;", connection);
            DataSet data = new DataSet();
            adapter.Fill(data);
            cmbStatus.ItemsSource = data.Tables[0].DefaultView;
            cmbPickupPoint.ItemsSource = data.Tables[1].DefaultView;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить справочники из базы данных.\nПодробности: "
                + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Подгружает данные выбранного заказа и его состав в поля формы.</summary>
    private void LoadOrder()
    {
        try
        {
            using SqlConnection connection = new SqlConnection(App.ConnectionString);
            using SqlCommand command = new SqlCommand(@"
                SELECT o.*, STUFF((SELECT ', ' + CAST(op.IDProduct AS varchar(10)) + ', '
                                          + CAST(op.ProductCount AS varchar(10))
                                   FROM OrderProduct op
                                   WHERE op.IDOrder = o.IDOrder
                                   FOR XML PATH('')), 1, 2, '') AS Composition
                FROM [Order] o WHERE o.IDOrder = @Id;", connection);
            command.Parameters.AddWithValue("@Id", _orderId);
            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();
            if (!reader.Read())
            {
                MessageBox.Show("Заказ не найден в базе данных.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
                return;
            }
            txtId.Text = reader["IDOrder"].ToString();
            txtComposition.Text = reader["Composition"].ToString();
            cmbStatus.SelectedValue = reader["IDStatus"];
            cmbPickupPoint.SelectedValue = reader["IDPickupPoint"];
            dpOrderDate.SelectedDate = Convert.ToDateTime(reader["OrderDate"]);
            dpDeliveryDate.SelectedDate = Convert.ToDateTime(reader["OrderDeliveryDate"]);
            txtCode.Text = reader["OrderCode"].ToString();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить данные заказа.\nПодробности: " + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Следующий код для получения: на 1 больше максимального в базе.</summary>
    private int GetNextCode()
    {
        try
        {
            using SqlConnection connection = new SqlConnection(App.ConnectionString);
            using SqlCommand command = new SqlCommand(
                "SELECT ISNULL(MAX(OrderCode), 900) + 1 FROM [Order];", connection);
            connection.Open();
            return (int)command.ExecuteScalar();
        }
        catch (Exception)
        {
            return 901;
        }
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        // ---- Разбор состава заказа: «ID товара, количество, ...» ----
        string[] parts = txtComposition.Text.Split(new[] { ',', ';' },
            StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < parts.Length; i++)
        {
            parts[i] = parts[i].Trim();
        }
        List<KeyValuePair<int, int>> items = new List<KeyValuePair<int, int>>();
        if (parts.Length == 0 || parts.Length % 2 != 0)
        {
            ShowError("Состав заказа указан неверно.\nВведите пары «ID товара, количество» " +
                "через запятую, например: 1, 2, 5, 1.", txtComposition);
            return;
        }
        try
        {
            using SqlConnection checkConnection = new SqlConnection(App.ConnectionString);
            checkConnection.Open();
            for (int i = 0; i < parts.Length; i += 2)
            {
                if (!int.TryParse(parts[i], out int productId) || productId <= 0)
                {
                    ShowError("Идентификатор товара «" + parts[i] +
                        "» не является положительным числом.", txtComposition);
                    return;
                }
                if (!int.TryParse(parts[i + 1], out int count) || count <= 0)
                {
                    ShowError("Количество товара «" + parts[i + 1] +
                        "» не является положительным числом.", txtComposition);
                    return;
                }
                using SqlCommand check = new SqlCommand(
                    "SELECT COUNT(*) FROM Product WHERE ProductID = @Id;", checkConnection);
                check.Parameters.AddWithValue("@Id", productId);
                if ((int)check.ExecuteScalar() == 0)
                {
                    ShowError("Товар с ID " + productId + " не найден в базе данных.", txtComposition);
                    return;
                }
                items.Add(new KeyValuePair<int, int>(productId, count));
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось проверить состав заказа.\nПодробности: " + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        if (cmbStatus.SelectedValue == null)
        {
            ShowError("Выберите статус заказа из выпадающего списка.", cmbStatus);
            return;
        }
        if (cmbPickupPoint.SelectedValue == null)
        {
            ShowError("Выберите адрес пункта выдачи из выпадающего списка.", cmbPickupPoint);
            return;
        }
        if (dpOrderDate.SelectedDate == null || dpDeliveryDate.SelectedDate == null)
        {
            ShowError("Укажите дату заказа и дату выдачи.", dpOrderDate);
            return;
        }
        if (dpDeliveryDate.SelectedDate.Value < dpOrderDate.SelectedDate.Value)
        {
            ShowError("Дата выдачи не может быть раньше даты заказа. Исправьте даты.", dpDeliveryDate);
            return;
        }
        // ---- Сохранение заказа и его состава одной транзакцией ----
        try
        {
            using SqlConnection connection = new SqlConnection(App.ConnectionString);
            connection.Open();
            using SqlTransaction transaction = connection.BeginTransaction();
            try
            {
                if (_orderId == 0)
                {
                    using SqlCommand command = new SqlCommand(@"
                        INSERT INTO [Order] (OrderDate, OrderDeliveryDate, IDPickupPoint,
                                             IDUser, OrderCode, IDStatus)
                        VALUES (@OrderDate, @DeliveryDate, @PickupPoint, NULL, @Code, @Status);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);", connection, transaction);
                    command.Parameters.AddWithValue("@OrderDate", dpOrderDate.SelectedDate.Value);
                    command.Parameters.AddWithValue("@DeliveryDate", dpDeliveryDate.SelectedDate.Value);
                    command.Parameters.AddWithValue("@PickupPoint", cmbPickupPoint.SelectedValue);
                    command.Parameters.AddWithValue("@Code", int.Parse(txtCode.Text));
                    command.Parameters.AddWithValue("@Status", cmbStatus.SelectedValue);
                    int newId = (int)command.ExecuteScalar();
                    SaveItems(connection, transaction, newId, items);
                }
                else
                {
                    using SqlCommand command = new SqlCommand(@"
                        UPDATE [Order]
                        SET OrderDate = @OrderDate, OrderDeliveryDate = @DeliveryDate,
                            IDPickupPoint = @PickupPoint, IDStatus = @Status
                        WHERE IDOrder = @Id;", connection, transaction);
                    command.Parameters.AddWithValue("@OrderDate", dpOrderDate.SelectedDate.Value);
                    command.Parameters.AddWithValue("@DeliveryDate", dpDeliveryDate.SelectedDate.Value);
                    command.Parameters.AddWithValue("@PickupPoint", cmbPickupPoint.SelectedValue);
                    command.Parameters.AddWithValue("@Status", cmbStatus.SelectedValue);
                    command.Parameters.AddWithValue("@Id", _orderId);
                    command.ExecuteNonQuery();
                    using SqlCommand clear = new SqlCommand(
                        "DELETE FROM OrderProduct WHERE IDOrder = @Id;", connection, transaction);
                    clear.Parameters.AddWithValue("@Id", _orderId);
                    clear.ExecuteNonQuery();
                    SaveItems(connection, transaction, _orderId, items);
                }
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
            MessageBox.Show("Данные заказа успешно сохранены в базе данных.",
                "Сохранение", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось сохранить заказ.\n" +
                "Проверьте корректность введённых данных и повторите попытку.\n" +
                "Подробности: " + ex.Message,
                "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private static void SaveItems(SqlConnection connection, SqlTransaction transaction,
        int orderId, List<KeyValuePair<int, int>> items)
    {
        foreach (KeyValuePair<int, int> item in items)
        {
            using SqlCommand command = new SqlCommand(
                "INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) " +
                "VALUES (@OrderId, @ProductId, @Count);", connection, transaction);
            command.Parameters.AddWithValue("@OrderId", orderId);
            command.Parameters.AddWithValue("@ProductId", item.Key);
            command.Parameters.AddWithValue("@Count", item.Value);
            command.ExecuteNonQuery();
        }
    }

    private void ShowError(string message, UIElement field)
    {
        MessageBox.Show(message, "Ошибка ввода данных",
            MessageBoxButton.OK, MessageBoxImage.Warning);
        field.Focus();
    }

    private void BtnCancel_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
