using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.Model.Domain.PayrollRun
{
    public class CprCalculateNi
    {
        //Current limitations: only assumes band A.
        public static readonly int EeNiLowerBand = 1048;
        public static readonly int EeNiUpperBand = 4189;
        public static readonly decimal EeNiLowerRate = 0.08M;
        public static readonly decimal EeNiUpperRate = 0.02M;

        public static readonly decimal ErNiRate = 0.15M;

        public decimal GetEmployeeNiAmount(decimal monthlyGross)
        {
            if (monthlyGross <= EeNiLowerBand) return 0; //TODO: account for minimum wage (559 currently)

            var niAble = monthlyGross - EeNiLowerBand;

            if (monthlyGross <= EeNiUpperBand) return niAble * EeNiLowerRate;

            var lowerNiAble = EeNiUpperBand - EeNiLowerBand;
            var upperNiAble = niAble - EeNiUpperBand;

            return (lowerNiAble * EeNiLowerRate) + (upperNiAble * EeNiUpperRate);
        }

        public decimal GetEmployerNiAmount(decimal monthlyGross)
        {
            return monthlyGross * ErNiRate;
        }
    }
}
