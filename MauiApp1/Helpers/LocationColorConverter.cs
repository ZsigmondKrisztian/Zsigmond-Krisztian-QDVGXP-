using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mobile_Motion_Tracker.Helpers
{
    internal class LocationColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if(value is string status)
            {
                switch(status)
                {
                    case "Helymeghatározás sikeres":
                        return Colors.LightGreen;
                    case "Helymeghatározás sikertelen":
                        return Colors.Red;
                    default: return Colors.Transparent;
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
