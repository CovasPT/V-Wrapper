using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace VRepWrapper.Core
{
   
        public class RadNumericValueConverter : IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
            if (value is float floatValue)
            {
                return (int)floatValue; // Convert to integer if needed
            }
            return 0;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            {
            if (value is int intValue)
            {
                return (float)intValue; // Convert back to float if needed
            }
            return 0f;
        }
    }
    }

