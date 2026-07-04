using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.Model.Domain.PayrollRun
{
    public class CprCalculatePension
    {
        public decimal GetEeContribution(decimal eeRate, decimal grossMonthly)
        {
            return grossMonthly * (eeRate / 100);
        }

        public decimal GetErContribution(decimal erRate, decimal grossMonthly)
        {
            return grossMonthly * (erRate / 100);
        }
    }
}
