using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BikeDrive.WPF.Converters
{
    public class GreaterThan15Converter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return false;
            try { return System.Convert.ToInt32(value) > 15; }
            catch { return false; }
        }
        public object ConvertBack(object value, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }
}