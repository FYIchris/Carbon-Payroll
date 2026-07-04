using CPR.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.ViewModel.Services
{
    public interface ICprLookupService
    {
        IEnumerable<string> GetMonths();

        IEnumerable<string> GetYears();
    }

    public class LookupService : ICprLookupService
    {
        public IEnumerable<string> GetMonths()
        {
            return Cpr.GetMonthsAsString();
        }
        public IEnumerable<string> GetYears()
        {
            return Cpr.GetYears();
        }
    }
}
