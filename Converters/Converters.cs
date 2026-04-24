using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SentinelMonitor.Converters;

public class IsGreaterThanConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value == null) return false;
        if (!double.TryParse(value.ToString(), out var val)) return false;
        if (!double.TryParse(parameter?.ToString(), out var threshold)) return false;
        
        return val > threshold;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class IndexConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not ContentPresenter presenter) return 0;
        
        var itemsControl = ItemsControl.ItemsControlFromItemContainer(presenter);
        if (itemsControl == null) return 0;
        
        return itemsControl.ItemContainerGenerator.IndexFromContainer(presenter);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
