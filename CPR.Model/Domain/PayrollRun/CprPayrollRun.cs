using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.Model.Domain.PayrollRun
{
    public class CprPayrollRun
    {
        //Current limitations:  - Only calculates monthly
        //                      - Assumes tax code 1257L
        //                      - No pre-tax benefits

        private readonly CprCalculateNi calcNi                   = new();
        private readonly CprCalculateTax calcTax                 = new();
        private readonly CprCalculatePension calcPension         = new();
        private readonly CprCalculateStudentLoan calcStudentLoan = new();

        private string _organisationName = string.Empty;

        public void Run(ICprOrganisation organisation)
        {
            _organisationName = organisation.Name;

            foreach (var employee in organisation.CurrentEmployees)
            {
                if (organisation.CurrentPayrollDate is null) return; //TODO: error handling
                var payrun = CalcEmployee(employee, organisation.CurrentPayrollDate); 
                organisation.AddPayrun(payrun);
            }
        }

        public void ReCalc(ICprEmployee employee)
        {
            //TODO
        }

        private CprEmployeePayRun CalcEmployee(ICprEmployee employee, CprPayrollDate date)
        {
            var grossMonthly    = Math.Round((decimal)employee.Salary / 12, 2);
            var taxAmount       = Math.Round(calcTax.GetEmployeeTax(grossMonthly), 2);
            var eeNiAmount      = Math.Round(calcNi.GetEmployeeNiAmount(grossMonthly), 2);
            var erNiAmount      = Math.Round(calcNi.GetEmployerNiAmount(grossMonthly), 2);
            var eePensionAmnt   = Math.Round(calcPension.GetEeContribution(employee.PensionRateEe, grossMonthly), 2);
            var erPensionAmnt   = Math.Round(calcPension.GetErContribution(employee.PensionRateEr, grossMonthly), 2);
            var studentLoanAmnt = Math.Round(employee.HasStudentLoan
                                             ? calcStudentLoan.GetStudentLoanAmount(grossMonthly)
                                             : 0, 2 );

            var totalDedns  = taxAmount + eeNiAmount + eePensionAmnt + studentLoanAmnt;
            var netPay      = grossMonthly - totalDedns;
            var ersAmnts    = erNiAmount + erPensionAmnt;

            return new
            (
                EmployeeId          : employee.Id,
                EmployeeName        : employee.Name,
                Organisation        : _organisationName,
                Date                : date,
                GrossMonthly        : grossMonthly,
                TaxPaid             : taxAmount,
                NiContribEe         : eeNiAmount,
                NiContribEr         : erNiAmount,
                PensionContribEe    : eePensionAmnt,
                PensionContribEr    : erPensionAmnt,
                StudentLoan         : studentLoanAmnt,
                TotalDedns          : totalDedns,
                TotalEePays         : ersAmnts,
                NetPay              : netPay
            ); //TODO: naming consistency?
        }
    }
}
