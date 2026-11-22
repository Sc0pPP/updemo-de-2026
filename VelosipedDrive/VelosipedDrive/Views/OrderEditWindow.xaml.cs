using System.Windows;
using VelosipedDrive.Models;
using VelosipedDrive.Services;

namespace VelosipedDrive.Views;

/// <summary>
/// Окно добавления нового заказа или редактирования существующего.
/// Доступно только администратору.
/// </summary>
public partial class OrderEditWindow : Window
{
    private readonly Order? _editingOrder;

    /// <summary>
    /// Создаёт окно добавления нового заказа (order = null)
    /// или редактирования существующего.
    /// </summary>
    /// <param name="order">Редактируемый заказ либо null для добавления.</param>
    public OrderEditWindow(Order? order)
    {
        InitializeComponent();
        _editingOrder = order;
        FillLookups();
        if (order == null)
        {
            Title = "Добавление заказа — " + Theme.CompanyName;
            rowId.Visibility = Visibility.Collapsed;
            dpOrderDate.SelectedDate = DateTime.Today;
            dpDeliveryDate.SelectedDate = DateTime.Today.AddDays(3);
            txtCode.Text = GetNextCode().ToString();
        }
        else
        {
            Title = "Редактирование заказа — " + Theme.CompanyName;
            txtId.Text = order.Id.ToString();
            txtComposition.Text = order.Composition;
            cmbStatus.SelectedItem = FindItem(cmbStatus, order.StatusId);
            cmbPickupPoint.SelectedItem = FindItem(cmbPickupPoint, order.PickupPointId);
            dpOrderDate.SelectedDate = order.OrderDate;
            dpDeliveryDate.SelectedDate = order.DeliveryDate;
            txtCode.Text = order.Code.ToString();
        }
    }

    private static object? FindItem(System.Windows.Controls.ComboBox comboBox, int id)
    {
        foreach (object item in comboBox.Items)
        {
            if (item is LookupItem lookup && lookup.Id == id)
            {
                return item;
            }
        }
        return null;
    }

    private static int GetNextCode()
    {
        try
        {
            return OrderService.GetNextCode();
        }
        catch (Exception)
        {
            return 901;
        }
    }

    private void FillLookups()
    {
        try
        {
            cmbStatus.ItemsSource = LookupService.GetOrderStatuses();
            cmbPickupPoint.ItemsSource = LookupService.GetPickupPoints();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить справочники из базы данных.\nПодробности: "
                + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        if (!ValidateInput(out Order order))
        {
            return;
        }
        try
        {
            if (_editingOrder == null)
            {
                OrderService.Insert(order);
            }
            else
            {
                order.Id = _editingOrder.Id;
                order.Code = _editingOrder.Code;
                OrderService.Update(order);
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

    /// <summary>Проверяет поля формы и собирает объект заказа.</summary>
    private bool ValidateInput(out Order order)
    {
        order = new Order();
        if (!TryParseComposition(txtComposition.Text, order))
        {
            return false;
        }
        if (cmbStatus.SelectedItem is not LookupItem status)
        {
            ShowInputError("Выберите статус заказа из выпадающего списка.", cmbStatus);
            return false;
        }
        if (cmbPickupPoint.SelectedItem is not LookupItem pickupPoint)
        {
            ShowInputError("Выберите адрес пункта выдачи из выпадающего списка.", cmbPickupPoint);
            return false;
        }
        if (dpOrderDate.SelectedDate == null)
        {
            ShowInputError("Укажите дату заказа.", dpOrderDate);
            return false;
        }
        if (dpDeliveryDate.SelectedDate == null)
        {
            ShowInputError("Укажите дату выдачи заказа.", dpDeliveryDate);
            return false;
        }
        if (dpDeliveryDate.SelectedDate.Value < dpOrderDate.SelectedDate.Value)
        {
            ShowInputError("Дата выдачи не может быть раньше даты заказа. " +
                "Исправьте даты и повторите сохранение.", dpDeliveryDate);
            return false;
        }
        order.OrderDate = dpOrderDate.SelectedDate.Value;
        order.DeliveryDate = dpDeliveryDate.SelectedDate.Value;
        order.StatusId = status.Id;
        order.PickupPointId = pickupPoint.Id;
        order.Code = _editingOrder?.Code ?? int.Parse(txtCode.Text);
        return true;
    }

    /// <summary>Разбирает состав заказа формата «ID, кол-во, ID, кол-во».</summary>
    private bool TryParseComposition(string text, Order order)
    {
        string[] parts = text.Split(new[] { ',', ';' },
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length == 0 || parts.Length % 2 != 0)
        {
            ShowInputError("Состав заказа указан неверно.\n" +
                "Введите пары «ID товара, количество» через запятую, например: 1, 2, 5, 1.",
                txtComposition);
            return false;
        }
        for (int i = 0; i < parts.Length; i += 2)
        {
            if (!int.TryParse(parts[i], out int productId) || productId <= 0)
            {
                ShowInputError("Идентификатор товара «" + parts[i] +
                    "» не является положительным числом. Исправьте состав заказа.", txtComposition);
                return false;
            }
            if (!int.TryParse(parts[i + 1], out int count) || count <= 0)
            {
                ShowInputError("Количество товара «" + parts[i + 1] +
                    "» не является положительным числом. Исправьте состав заказа.", txtComposition);
                return false;
            }
            if (ProductService.GetById(productId) == null)
            {
                ShowInputError("Товар с ID " + productId +
                    " не найден в базе данных. Исправьте состав заказа.", txtComposition);
                return false;
            }
            order.Items.Add(new OrderItem { ProductId = productId, Count = count });
        }
        return true;
    }

    private void ShowInputError(string message, System.Windows.UIElement field)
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
