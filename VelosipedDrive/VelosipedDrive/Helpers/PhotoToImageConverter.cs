using System.Globalization;
using System.Windows.Data;
using VelosipedDrive.Helpers;

namespace VelosipedDrive.Helpers;

/// <summary>
/// Преобразует относительный путь фотографии товара в изображение;
/// при отсутствии фото подставляет картинку-заглушку из ресурсов.
/// </summary>
[ValueConversion(typeof(string), typeof(System.Windows.Media.ImageSource))]
public class PhotoToImageConverter : IValueConverter
{
    /// <summary>Возвращает изображение товара или картинку-заглушку.</summary>
    public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return ImageHelper.LoadPhoto(value as string);
    }

    /// <summary>Обратное преобразование не поддерживается.</summary>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
