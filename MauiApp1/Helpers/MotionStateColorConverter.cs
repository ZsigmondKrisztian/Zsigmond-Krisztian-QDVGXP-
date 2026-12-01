using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mobile_Motion_Tracker.Helpers
{
    class MotionStateColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string motionstate)
            {

                switch (motionstate)
                {
                    case "Nyugalomban":
                        return Colors.LightGreen;
                    case "Enyhe mozgás":
                        return Colors.Orange;
                    case "Erős mozgás":
                        return Colors.Red;
                    default:
                        return Colors.Transparent;
                }       
               
            }
            return Colors.Transparent;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
