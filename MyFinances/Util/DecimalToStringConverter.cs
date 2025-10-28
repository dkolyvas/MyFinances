using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace MyFinances.Util
{
    internal class DecimalToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(value is decimal dec)
            {
                return dec.ToString()??string.Empty;
            }
            else
            {
                return string.Empty;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(value is string str)
            {
                if (str.IsNullOrEmpty()) return (decimal)0;
                if (str.Substring(str.Length - 1)=="." || str.Substring(str.Length -1) == ",") return Binding.DoNothing;
                if(decimal.TryParse(str,NumberStyles.Float,CultureInfo.CurrentCulture, out decimal dec))
                {
                    return Math.Round(dec,2);
                }
                
            }
            
            return Binding.DoNothing;
           
        }
    }
}
