using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.Model.Domain.PayrollRun
{
    public class CprCalculateStudentLoan
    {
        // Assumes plan 1
        public readonly int Threshold = 2241;
        public readonly decimal Rate = 0.09M;

        public decimal GetStudentLoanAmount(decimal monthlyGross)
        {
            var qualifyingIncome = monthlyGross - Threshold;
            if (qualifyingIncome <= 0) return 0;
            return qualifyingIncome * Rate;
        }
    }
}
