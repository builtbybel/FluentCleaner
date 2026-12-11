using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;

namespace FluentCleaner.Converters;

// bool -> Visibility needs no converter, x:Bind does that on its own.
// a string can't, so this one stays

/// <summary>Tree chevron: collapsed points right, expanded points down.</summary>
public partial class BoolToChevronConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language) =>
        ((char)(value is true ? 0xE70D : 0xE76C)).ToString();

    public object ConvertBack(object value, Type targetType, object parameter, string language) =>
        throw new NotImplementedException();
}

/// <summary>Shows UI only when a string has content.</summary>
public partial class NullToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language) =>
        value is string s && !string.IsNullOrWhiteSpace(s)
            ? Visibility.Visible
            : Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType, object parameter, string language) =>
        throw new NotImplementedException();
}
