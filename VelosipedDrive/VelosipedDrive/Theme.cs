using System.Windows;
using System.Windows.Media;

namespace VelosipedDrive;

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
        new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6A5ACD"));

    /// <summary>Цвет акцентирования внимания на целевом действии.</summary>
    public static readonly SolidColorBrush AccentBackground =
        new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4B0082"));

    /// <summary>Фон строки со скидкой более 15%.</summary>
    public static readonly SolidColorBrush BigDiscountBackground =
        new SolidColorBrush((Color)ColorConverter.ConvertFromString("#483D8B"));

    /// <summary>Фон строки товара, отсутствующего на складе (серым цветом).</summary>
    public static readonly SolidColorBrush OutOfStockBackground =
        new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D3D3D3"));

    /// <summary>Порог действующей скидки для усиленной подсветки строки.</summary>
    public const int BigDiscountThreshold = 15;

    /// <summary>Название организации, отображаемое в заголовках окон.</summary>
    public const string CompanyName = "ООО «ВелосипедДрайв»";
}
