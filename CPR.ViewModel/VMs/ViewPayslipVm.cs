using CPR.Model.Domain;
using CPR.ViewModel.Commands;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.ViewModel.VMs
{
    public class ViewPayslipVm(CprEmployeePayRun payRun, IServiceProvider provider ) : ViewModelBase(provider)
    {
        public string EmployeeName     { get; } = payRun.EmployeeName;
        public string EmployeeId       { get; } = payRun.EmployeeId;
        public string OrganisationName { get; } = payRun.Organisation;
        public CprPayrollDate PayDate  { get; } = payRun.Date;

        public decimal GrossPay    { get; } = payRun.GrossMonthly;
        public decimal ErNi        { get; } = payRun.NiContribEr;
        public decimal ErPension   { get; } = payRun.PensionContribEr;
        public decimal TaxPaid     { get; } = payRun.TaxPaid;
        public decimal EeNi        { get; } = payRun.NiContribEe;
        public decimal EePension   { get; } = payRun.PensionContribEe;
        public decimal StudentLoan { get; } = payRun.StudentLoan;
        public decimal TotalDedn   { get; } = payRun.TotalDedns;
        public decimal NetPay      { get; } = payRun.NetPay;
    }
}
