using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MirIgrushek.Models;
using MirIgrushek.Services;

namespace MirIgrushek.Views;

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

    /// <summary>Фильтрует товары по выбранному поставщику.</summary>
    private IEnumerable<Product> ApplyFilter(IEnumerable<Product> query)
    {
        if (cmbFilter.SelectedItem is LookupItem supplier && supplier.Id > 0)
        {
            return query.Where(p => p.SupplierId == supplier.Id);
        }
        return query;
    }

    /// <summary>Заполняет фильтр списком поставщиков из базы данных.</summary>
    private void FillFilter()
    {
        cmbFilter.Items.Add(new LookupItem { Id = 0, Name = "Все поставщики" });
        foreach (LookupItem supplier in LookupService.GetSuppliers())
        {
            cmbFilter.Items.Add(supplier);
        }
        cmbFilter.DisplayMemberPath = "Name";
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
