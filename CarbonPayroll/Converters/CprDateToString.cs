using CPR.Model.Domain;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;

namespace CPR.View.Converters
{
    public class CprDateToStringConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is CprPayrollDate payrollDate)
            {
                return ($"{payrollDate.Month} {payrollDate.Year}");
            }
            return " - ";
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
