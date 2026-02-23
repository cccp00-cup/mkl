using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace DivinationSharp.Converters;

/// <summary>
/// 布尔值到画刷的转换器
/// </summary>
public class BoolToBrushConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isTrue && parameter is string param)
        {
            var parts = param.Split('|');
            if (parts.Length == 2)
            {
                var colorStr = isTrue ? parts[0] : parts[1];
                if (Color.TryParse(colorStr, out var color))
                {
                    return new SolidColorBrush(color);
                }
            }
        }
        return new SolidColorBrush(Colors.Transparent);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
