using System.Collections;
using System.Globalization;
using Microsoft.Maui.Controls.Shapes;

namespace FitISO.Maui.Converters
{
    public class GroupedCornersConverter : IMultiValueConverter
    {
        public double Large { get; set; } = 24;
        public double Small { get; set; } = 6;

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            var item = values.Length > 0 ? values[0] : null;
            var items = values.Length > 1 ? values[1] as IList : null;
            var hasItems = items is { Count: > 0 };

            var top = hasItems && ReferenceEquals(items![0], item) ? Large : Small;
            var bottom = hasItems && ReferenceEquals(items![items.Count - 1], item) ? Large : Small;

            return new RoundRectangle { CornerRadius = new CornerRadius(top, top, bottom, bottom) };
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}