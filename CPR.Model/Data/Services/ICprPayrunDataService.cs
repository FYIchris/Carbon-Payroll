using CPR.Model.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.Model.Data.Services
{
    public interface ICprPayrunDataService
    {
        IReadOnlyCollection<CprEmployeePayRun> GetAllPayruns();
        IReadOnlyCollection<CprEmployeePayRun> GetCurrentPayruns();
        IReadOnlyCollection<CprEmployeePayRun> GetPayrun(CprPayrollDate date);
        IReadOnlySet<CprPayrollDate> GetAllPayrunDates();
        void WritePayrun(CprEmployeePayRun payrun);
        void SetPayrollDate(CprPayrollDate? date);
    }
}
