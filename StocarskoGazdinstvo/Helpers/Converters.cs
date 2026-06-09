using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace StocarskoGazdinstvo.Converters
{
    public class StringToVisibilityConverter : IValueConverter
    {
        public static readonly StringToVisibilityConverter Instance = new();
        public object Convert(object value, Type t, object p, CultureInfo c)
            => string.IsNullOrEmpty(value?.ToString()) ? Visibility.Collapsed : Visibility.Visible;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    public class BoolToVisibilityConverter : IValueConverter
    {
        public static readonly BoolToVisibilityConverter Instance = new();
        public object Convert(object value, Type t, object p, CultureInfo c)
            => value is true ? Visibility.Visible : Visibility.Collapsed;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    public class InverseBoolToVisibilityConverter : IValueConverter
    {
        public static readonly InverseBoolToVisibilityConverter Instance = new();
        public object Convert(object value, Type t, object p, CultureInfo c)
            => value is true ? Visibility.Collapsed : Visibility.Visible;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    public class DopunaStatusConverter : IValueConverter
    {
        public static readonly DopunaStatusConverter Instance = new();
        public object Convert(object value, Type t, object p, CultureInfo c)
            => value is true ? "POTREBNA DOPUNA" : "OK";
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    public class PercentToWidthConverter : System.Windows.Data.IMultiValueConverter
    {
        public object Convert(object[] values, System.Type targetType, object parameter,
            System.Globalization.CultureInfo culture)
        {
            if (values.Length < 2) return 0.0;
            double pct   = System.Convert.ToDouble(values[0]);
            double width = System.Convert.ToDouble(values[1]);
            return width * (pct / 100.0);
        }
        public object[] ConvertBack(object value, System.Type[] targetTypes,
            object parameter, System.Globalization.CultureInfo culture)
            => throw new System.NotImplementedException();
    }
}
