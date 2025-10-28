using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace MyFinances.Util
{
    internal class BoolToCheckedConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if( value is bool b && parameter is string target)
            {
                return (target == "True") ? b : !b;
            }
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if( value is bool isChecked && isChecked && parameter is string target)
            {
                return (target == "True");
            }
            return Binding.DoNothing;
        }
    }
}
