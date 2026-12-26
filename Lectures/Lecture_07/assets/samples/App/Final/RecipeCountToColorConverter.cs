using System.Globalization;

namespace Lecture07.Final;

#region converter
public class RecipeCountToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is > 0 ? Colors.Black : Colors.Gray;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
#endregion
