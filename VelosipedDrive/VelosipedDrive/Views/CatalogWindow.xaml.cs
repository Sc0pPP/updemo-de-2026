using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using VelosipedDrive.Models;
using VelosipedDrive.Services;

namespace VelosipedDrive.Views;

/// <summary>
/// Окно со списком товаров. Гость и авторизированный клиент видят товары
/// без фильтрации, сортировки и поиска; менеджер дополнительно получает
/// поиск, сортировку, фильтрацию и доступ к заказам; администратор —
/// полное управление товарами и заказами.
/// </summary>
public partial class CatalogWindow : Window
{
    private List<Product> _allProducts = new List<Product>();

    private bool CanUseTools => !Session.IsGuest
        && Session.CurrentUser!.RoleName == "Менеджер"
            || !Session.IsGuest && Session.CurrentUser!.RoleName == "Администратор";

    private bool CanEditProducts => !Session.IsGuest
        && Session.CurrentUser!.RoleName == "Администратор";

    /// <summary>Создаёт окно списка товаров и настраивает интерфейс по роли пользователя.</summary>
    public CatalogWindow()
    {
        InitializeComponent();
        txtUser.Text = Session.IsGuest ? "Гость" : Session.CurrentUser!.FullName;
        if (CanUseTools)
        {
            panelTools.Visibility = Visibility.Visible;
            btnOrders.Visibility = Visibility.Visible;
            FillFilter();
        }
        else
        {
            txtViewOnly.Visibility = Visibility.Visible;
        }
        if (CanEditProducts)
        {
            btnAdd.Visibility = Visibility.Visible;
            btnDelete.Visibility = Visibility.Visible;
        }
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        LoadProducts();
    }

    private void LoadProducts()
    {
        try
        {
            _allProducts = ProductService.GetAll();
            ApplyView();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить список товаров из базы данных.\n" +
                "Проверьте подключение и повторите попытку.\nПодробности: " + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Применяет поиск, фильтрацию и сортировку в реальном времени.</summary>
    private void ApplyView()
    {
        IEnumerable<Product> query = _allProducts;
        if (CanUseTools)
        {
            query = ApplyFilter(query);
            string search = txtSearch.Text.Trim();
            if (search.Length > 0)
            {
                query = query.Where(p => p.MatchesSearch(search));
            }
            query = ApplySort(query);
        }
        listProducts.ItemsSource = query.ToList();
    }

    /// <summary>Фильтрует товары по диапазону действующей скидки.</summary>
    private IEnumerable<Product> ApplyFilter(IEnumerable<Product> query)
    {
        return cmbFilter.SelectedIndex switch
        {
            1 => query.Where(p => p.Discount < 12),
            2 => query.Where(p => p.Discount >= 12 && p.Discount < 19),
            3 => query.Where(p => p.Discount >= 19),
            _ => query
        };
    }

    /// <summary>Заполняет фильтр диапазонами скидки.</summary>
    private void FillFilter()
    {
        cmbFilter.Items.Add("Все диапазоны");
        cmbFilter.Items.Add("0–11,99 %");
        cmbFilter.Items.Add("12–18,99 %");
        cmbFilter.Items.Add("19 % и более");
        cmbFilter.SelectedIndex = 0;
    }


    /// <summary>Сортирует товары по выбранному критерию и направлению.</summary>
    private IEnumerable<Product> ApplySort(IEnumerable<Product> query)
    {
        return cmbSort.SelectedIndex switch
        {
            1 => query.OrderBy(p => p.Price),
            2 => query.OrderByDescending(p => p.Price),
            3 => query.OrderBy(p => p.Stock),
            4 => query.OrderByDescending(p => p.Stock),
            5 => query.OrderBy(p => p.Discount),
            6 => query.OrderByDescending(p => p.Discount),
            _ => query
        };
    }


    private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
    {
        ApplyView();
    }

    private void CmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ApplyView();
    }

    private void CmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ApplyView();
    }

    private void BtnBack_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void BtnOrders_Click(object sender, RoutedEventArgs e)
    {
        OrdersWindow ordersWindow = new OrdersWindow();
        ordersWindow.ShowDialog();
    }

    /// <summary>
    /// Проверяет, не открыто ли уже окно добавления/редактирования товара:
    /// одновременно допускается не более одного такого окна.
    /// </summary>
    private static bool EditWindowAlreadyOpen()
    {
        bool open = Application.Current.Windows.OfType<ProductEditWindow>().Any();
        if (open)
        {
            MessageBox.Show("Окно добавления/редактирования товара уже открыто.\n" +
                "Завершите работу с текущим товаром, чтобы открыть другое окно.",
                "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        return open;
    }

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        if (EditWindowAlreadyOpen())
        {
            return;
        }
        ProductEditWindow editWindow = new ProductEditWindow(null);
        if (editWindow.ShowDialog() == true)
        {
            LoadProducts();
        }
    }

    private void ListProducts_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (!CanEditProducts || listProducts.SelectedItem is not Product product)
        {
            return;
        }
        if (EditWindowAlreadyOpen())
        {
            return;
        }
        ProductEditWindow editWindow = new ProductEditWindow(product);
        if (editWindow.ShowDialog() == true)
        {
            LoadProducts();
        }
    }

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (listProducts.SelectedItem is not Product product)
        {
            MessageBox.Show("Выберите товар в списке, который необходимо удалить.",
                "Удаление товара", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        MessageBoxResult answer = MessageBox.Show(
            "Вы собираетесь безвозвратно удалить товар:\n«" + product.Name + "».\n" +
            "Это действие нельзя отменить. Продолжить?",
            "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes)
        {
            return;
        }
        try
        {
            if (ProductService.IsInOrder(product.Id))
            {
                MessageBox.Show("Товар «" + product.Name +
                    "» присутствует хотя бы в одном заказе и не может быть удалён.\n" +
                    "Чтобы удалить товар, сначала удалите связанные с ним заказы.",
                    "Удаление невозможно", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            ProductService.Delete(product.Id);
            Helpers.ImageHelper.DeletePhotoIfOwned(product.Photo);
            MessageBox.Show("Товар «" + product.Name + "» успешно удалён.",
                "Удаление завершено", MessageBoxButton.OK, MessageBoxImage.Information);
            LoadProducts();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось удалить товар.\nПодробности: " + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
