using System.Globalization;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using VelosipedDrive.Helpers;
using VelosipedDrive.Models;
using VelosipedDrive.Services;

namespace VelosipedDrive.Views;

/// <summary>
/// Окно добавления нового товара или редактирования существующего.
/// Доступно только администратору; одновременно может быть открыто
/// не более одного такого окна.
/// </summary>
public partial class ProductEditWindow : Window
{
    private readonly Product? _editingProduct;
    private string? _pickedPhotoPath;
    private string? _oldPhoto;

    /// <summary>
    /// Создаёт окно добавления нового товара (product = null)
    /// или редактирования существующего.
    /// </summary>
    /// <param name="product">Редактируемый товар либо null для добавления.</param>
    public ProductEditWindow(Product? product)
    {
        InitializeComponent();
        _editingProduct = product;
        FillLookups();
        if (product == null)
        {
            Title = "Добавление товара — " + Theme.CompanyName;
            imgPhoto.Source = ImageHelper.LoadPhoto(null);
            txtDiscount.Text = "0";
            txtStock.Text = "0";
        }
        else
        {
            Title = "Редактирование товара — " + Theme.CompanyName;
            txtId.Text = product.Id.ToString();
            txtName.Text = product.Name;
            cmbCategory.SelectedItem = FindItem(cmbCategory, product.CategoryId);
            txtManufacturer.Text = product.ManufacturerName;
            cmbSupplier.SelectedItem = FindItem(cmbSupplier, product.SupplierId);
            txtPrice.Text = product.Price.ToString("0.00", CultureInfo.CurrentCulture);
            cmbUnit.SelectedItem = FindItem(cmbUnit, product.UnitId);
            txtStock.Text = product.Stock.ToString(CultureInfo.CurrentCulture);
            txtDiscount.Text = product.Discount.ToString(CultureInfo.CurrentCulture);
            txtDescription.Text = product.Description ?? string.Empty;
            imgPhoto.Source = ImageHelper.LoadPhoto(product.Photo);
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

    private void FillLookups()
    {
        try
        {
            cmbCategory.ItemsSource = LookupService.GetCategories();
            cmbSupplier.ItemsSource = LookupService.GetSuppliers();
            cmbUnit.ItemsSource = LookupService.GetUnits();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить справочники из базы данных.\nПодробности: "
                + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnPickPhoto_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dialog = new OpenFileDialog
        {
            Title = "Выбор фотографии товара",
            Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
        };
        if (dialog.ShowDialog() != true)
        {
            return;
        }
        _pickedPhotoPath = dialog.FileName;
        BitmapImage preview = new BitmapImage();
        preview.BeginInit();
        preview.CacheOption = BitmapCacheOption.OnLoad;
        preview.UriSource = new Uri(_pickedPhotoPath, UriKind.Absolute);
        preview.EndInit();
        imgPhoto.Source = preview;
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        if (!ValidateInput(out Product product))
        {
            return;
        }
        try
        {
            string? newPhoto = null;
            if (_pickedPhotoPath != null)
            {
                // Фото уменьшается до 300x200 и сохраняется в папку приложения
                newPhoto = ImageHelper.SavePhoto(_pickedPhotoPath);
                product.Photo = newPhoto;
            }
            if (_editingProduct == null)
            {
                ProductService.Insert(product);
            }
            else
            {
                product.Id = _editingProduct.Id;
                if (product.Photo == null)
                {
                    product.Photo = _editingProduct.Photo;
                }
                ProductService.Update(product);
            }
            // Старое изображение удаляется из папки приложения после замены
            if (newPhoto != null && _editingProduct != null)
            {
                ImageHelper.DeletePhotoIfOwned(_oldPhoto);
            }
            MessageBox.Show("Данные товара успешно сохранены в базе данных.",
                "Сохранение", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось сохранить товар.\n" +
                "Проверьте корректность введённых данных и повторите попытку.\n" +
                "Подробности: " + ex.Message,
                "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Проверяет поля формы и собирает объект товара.</summary>
    private bool ValidateInput(out Product product)
    {
        product = new Product();
        if (txtName.Text.Trim().Length == 0)
        {
            ShowInputError("Введите наименование товара.", txtName);
            return false;
        }
        if (cmbCategory.SelectedItem is not LookupItem category)
        {
            ShowInputError("Выберите категорию товара из выпадающего списка.", cmbCategory);
            return false;
        }
        string manufacturer = txtManufacturer.Text.Trim();
        if (manufacturer.Length == 0)
        {
            ShowInputError("Введите название производителя.", txtManufacturer);
            return false;
        }
        if (cmbSupplier.SelectedItem is not LookupItem supplier)
        {
            ShowInputError("Выберите поставщика из выпадающего списка.", cmbSupplier);
            return false;
        }
        if (!TryParseDecimal(txtPrice.Text, out decimal price) || price < 0)
        {
            ShowInputError("Цена указана неверно. Введите неотрицательное число " +
                "(допускаются сотые части, например 1999,99).", txtPrice);
            return false;
        }
        if (cmbUnit.SelectedItem is not LookupItem unit)
        {
            ShowInputError("Выберите единицу измерения из выпадающего списка.", cmbUnit);
            return false;
        }
        if (!int.TryParse(txtStock.Text.Trim(), NumberStyles.Integer,
                CultureInfo.CurrentCulture, out int stock) || stock < 0)
        {
            ShowInputError("Количество на складе указано неверно. " +
                "Введите целое неотрицательное число.", txtStock);
            return false;
        }
        if (!int.TryParse(txtDiscount.Text.Trim(), NumberStyles.Integer,
                CultureInfo.CurrentCulture, out int discount) || discount < 0 || discount > 100)
        {
            ShowInputError("Скидка указана неверно. Введите целое число от 0 до 100.", txtDiscount);
            return false;
        }
        product.Name = txtName.Text.Trim();
        product.Description = txtDescription.Text.Trim();
        product.CategoryId = category.Id;
        product.ManufacturerName = manufacturer;
        product.SupplierId = supplier.Id;
        product.Price = price;
        product.UnitId = unit.Id;
        product.Stock = stock;
        product.Discount = discount;
        if (_editingProduct != null)
        {
            _oldPhoto = _editingProduct.Photo;
        }
        return true;
    }

    private static bool TryParseDecimal(string text, out decimal value)
    {
        return decimal.TryParse(text.Trim().Replace(".", ","),
            NumberStyles.Any, CultureInfo.CurrentCulture, out value);
    }

    private void ShowInputError(string message, System.Windows.UIElement field)
    {
        MessageBox.Show(message + "\nИсправьте выделенное поле и повторите сохранение.",
            "Ошибка ввода данных", MessageBoxButton.OK, MessageBoxImage.Warning);
        field.Focus();
    }

    private void BtnCancel_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
