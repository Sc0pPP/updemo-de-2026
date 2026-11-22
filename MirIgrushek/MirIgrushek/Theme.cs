using System.Windows;
using System.Windows.Media;

namespace MirIgrushek;

/// <summary>
/// Цветовая схема приложения согласно руководству по стилю задания.
/// Основной фон — белый, дополнительный фон и цвет акцента — ниже.
/// </summary>
public static class Theme
{
    /// <summary>Основной фон окон (белый).</summary>
    public static readonly SolidColorBrush MainBackground =
        new SolidColorBrush(Colors.White);

    /// <summary>Дополнительный фон панелей.</summary>
    public static readonly SolidColorBrush SecondaryBackground =
        new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F5DEB3"));

    /// <summary>Цвет акцентирования внимания на целевом действии.</summary>
    public static readonly SolidColorBrush AccentBackground =
        new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DEB887"));

    /// <summary>Фон строки со скидкой более 17%.</summary>
    public static readonly SolidColorBrush BigDiscountBackground =
        new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFDEAD"));

    /// <summary>Фон строки товара, отсутствующего на складе (голубым цветом).</summary>
    public static readonly SolidColorBrush OutOfStockBackground =
        new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ADD8E6"));

    /// <summary>Порог действующей скидки для усиленной подсветки строки.</summary>
    public const int BigDiscountThreshold = 17;

    /// <summary>Название организации, отображаемое в заголовках окон.</summary>
    public const string CompanyName = "ООО «МирИгрушек»";
}
