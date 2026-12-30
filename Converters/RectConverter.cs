using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;

namespace DariuszLabaj.MaterialTheme.Wpf.Converters
{
    internal class RectConverter : MarkupExtension, IMultiValueConverter
    {
        public RectConverter() { }

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length != 2 ||
                values[0] is not double width ||
                values[1] is not double height ||
                double.IsNaN(width) ||
                double.IsNaN(height) ||
                double.IsInfinity(width) ||
                double.IsInfinity(height) ||
                width < 0 ||
                height < 0)
                return DependencyProperty.UnsetValue;
            return new Rect(0, 0, width, height);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return this;
        }
    }
}
