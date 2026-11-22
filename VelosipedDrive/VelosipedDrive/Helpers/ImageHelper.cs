using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace VelosipedDrive.Helpers;

/// <summary>
/// Загрузка и сохранение фотографий товаров.
/// Все изображения хранятся в папке images рядом с исполняемым файлом
/// приложения; в базе данных хранится только относительный путь.
/// </summary>
public static class ImageHelper
{
    /// <summary>Максимальная ширина фотографии товара, пикселей.</summary>
    public const int MaxPhotoWidth = 300;

    /// <summary>Максимальная высота фотографии товара, пикселей.</summary>
    public const int MaxPhotoHeight = 200;

    /// <summary>Полный путь к папке images рядом с приложением.</summary>
    public static string ImagesDirectory =>
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");

    /// <summary>Полный путь к папке с фотографиями товаров.</summary>
    public static string ProductsDirectory =>
        Path.Combine(ImagesDirectory, "Products");

    /// <summary>
    /// Загружает фотографию товара; если файл отсутствует, возвращает
    /// картинку-заглушку picture.png из ресурсов.
    /// </summary>
    /// <param name="relativePath">Относительный путь из базы данных.</param>
    public static BitmapImage? LoadPhoto(string? relativePath)
    {
        string? fullPath = ResolvePath(relativePath);
        if (fullPath == null)
        {
            return null;
        }
        BitmapImage image = new BitmapImage();
        image.BeginInit();
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.UriSource = new Uri(fullPath, UriKind.Absolute);
        image.EndInit();
        return image;
    }

    private static string? ResolvePath(string? relativePath)
    {
        if (!string.IsNullOrWhiteSpace(relativePath))
        {
            string fullPath = Path.Combine(ImagesDirectory, relativePath);
            if (File.Exists(fullPath))
            {
                return fullPath;
            }
        }
        string placeholder = Path.Combine(ImagesDirectory, "picture.png");
        return File.Exists(placeholder) ? placeholder : null;
    }

    /// <summary>
    /// Копирует выбранное изображение в папку приложения, уменьшая его
    /// до размеров не более 300x200 пикселей.
    /// </summary>
    /// <param name="sourcePath">Исходный файл, выбранный администратором.</param>
    /// <returns>Относительный путь сохранённого файла для записи в БД.</returns>
    public static string SavePhoto(string sourcePath)
    {
        Directory.CreateDirectory(ProductsDirectory);
        BitmapImage original = new BitmapImage(new Uri(sourcePath, UriKind.Absolute));
        double scale = Math.Min(MaxPhotoWidth / original.PixelWidth,
                                MaxPhotoHeight / original.PixelHeight);
        scale = Math.Min(scale, 1.0);
        TransformedBitmap resized = new TransformedBitmap(original,
            new ScaleTransform(scale, scale));
        string fileName = Guid.NewGuid().ToString("N") + ".JPG";
        string fullPath = Path.Combine(ProductsDirectory, fileName);
        JpegBitmapEncoder encoder = new JpegBitmapEncoder();
        encoder.QualityLevel = 90;
        encoder.Frames.Add(BitmapFrame.Create(resized));
        using FileStream stream = new FileStream(fullPath, FileMode.Create);
        encoder.Save(stream);
        return "Products/" + fileName;
    }

    /// <summary>
    /// Удаляет ранее сохранённую фотографию товара из папки приложения.
    /// </summary>
    /// <param name="relativePath">Относительный путь из базы данных.</param>
    public static void DeletePhotoIfOwned(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath) || !relativePath.StartsWith("Products/"))
        {
            return;
        }
        string fullPath = Path.Combine(ImagesDirectory, relativePath);
        if (File.Exists(fullPath) && Path.GetDirectoryName(fullPath) == ProductsDirectory)
        {
            File.Delete(fullPath);
        }
    }
}
