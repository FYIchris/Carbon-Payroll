using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.ViewModel.Services
{
    public static class InputValidation
    {
        public static bool ValidateAsPercentage(string input, out double percent, bool allowNegative=false, bool max100=true)
        {
            input = input.Trim();
            if (input.EndsWith('%')) input = input[0..^1];
            try
            {
                var result = Convert.ToDouble(input);

                if (!allowNegative && result < 0) throw new Exception();

                if (max100 && Math.Abs(result) > 100) throw new Exception();
                
                percent = result;
                return true;
            }
            catch
            {
                percent = 0;
                return false;
            }
        }

        public static bool ValidateAsMonetaryAmount(string input, out double amount)
        {
            input = input.Trim();
            if (input.StartsWith('£')) input = input[1..^0];
            try
            {
                var result = Convert.ToDouble(input);
                amount = Math.Round(result, 2);
                return true;
            }
            catch
            {
                amount = 0;
                return false;
            }
        }
    }
}
