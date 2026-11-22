using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using VelosipedDrive.Models;
using VelosipedDrive.Services;

namespace VelosipedDrive.Views;

/// <summary>
/// Окно со списком заказов. Доступно менеджеру (просмотр)
/// и администратору (полное управление заказами).
/// </summary>
public partial class OrdersWindow : Window
{
    private List<Order> _allOrders = new List<Order>();

    private bool CanEditOrders => !Session.IsGuest
        && Session.CurrentUser!.RoleName == "Администратор";

    /// <summary>Создаёт окно списка заказов и настраивает права редактирования.</summary>
    public OrdersWindow()
    {
        InitializeComponent();
        txtUser.Text = Session.IsGuest ? "Гость" : Session.CurrentUser!.FullName;
        if (CanEditOrders)
        {
            btnAdd.Visibility = Visibility.Visible;
            btnDelete.Visibility = Visibility.Visible;
        }
        else
        {
            txtHint.Text = "Режим просмотра: изменение заказов доступно только администратору.";
        }
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        LoadOrders();
    }

    private void LoadOrders()
    {
        try
        {
            _allOrders = OrderService.GetAll();
            listOrders.ItemsSource = _allOrders;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить список заказов из базы данных.\nПодробности: "
                + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnBack_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        OrderEditWindow editWindow = new OrderEditWindow(null);
        if (editWindow.ShowDialog() == true)
        {
            LoadOrders();
        }
    }

    private void ListOrders_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (!CanEditOrders || listOrders.SelectedItem is not Order order)
        {
            return;
        }
        OrderEditWindow editWindow = new OrderEditWindow(order);
        if (editWindow.ShowDialog() == true)
        {
            LoadOrders();
        }
    }

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (listOrders.SelectedItem is not Order order)
        {
            MessageBox.Show("Выберите заказ в списке, который необходимо удалить.",
                "Удаление заказа", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        MessageBoxResult answer = MessageBox.Show(
            "Вы собираетесь безвозвратно удалить заказ №" + order.Id + ".\n" +
            "Это действие нельзя отменить. Продолжить?",
            "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes)
        {
            return;
        }
        try
        {
            OrderService.Delete(order.Id);
            MessageBox.Show("Заказ №" + order.Id + " успешно удалён.",
                "Удаление завершено", MessageBoxButton.OK, MessageBoxImage.Information);
            LoadOrders();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось удалить заказ.\nПодробности: " + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
