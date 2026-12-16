using System;
using System.Globalization;
using System.Windows.Data;

namespace SchoolReport.Helpers
{
    public class ConduiteConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string normalConduite = (string)value;
            string nomale = normalConduite.Replace("_","");
            return nomale;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
