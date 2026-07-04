using CPR.Model.Data;
using CPR.Model.Data.Repos;
using CPR.Model.Data.Services;
using CPR.Model.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.ViewModel.Services
{
    public class CprPayrunDataService : CprOrgBasedDataService<CprEmployeePayRun>, ICprPayrunDataService
    {
        protected override CprPayrunRepo Repo { get; }

        public CprPayrunDataService(MainVm main, ICprData data) : base(main, data)
        {
            Repo = _data.GetPayrunRepo(_org);
        }

        public IReadOnlyCollection<CprEmployeePayRun> GetAllPayruns() 
        {
            return Repo.GetAll();
        }

        public IReadOnlyCollection<CprEmployeePayRun> GetCurrentPayruns() 
        {
            if (_org.CurrentPayrollDate is null) return [];
            return Repo.GetAllWhere(IsCurrentPayrun); //TODO: Add 'GetCurrent()' to ICprRepo
        }

        public IReadOnlySet<CprPayrollDate> GetAllPayrunDates()
        {
            return Repo.GetAllPayrunDates();
        }

        public void WritePayrun(CprEmployeePayRun payrun)
        {
            _data.Write<CprEmployeePayRun>(payrun);
        }

        private bool IsCurrentPayrun(CprEmployeePayRun payrun)
        {
            return _org.CurrentPayrollDate is not null &&
                   payrun.Date == _org.CurrentPayrollDate;
        }

        public IReadOnlyCollection<CprEmployeePayRun> GetPayrun(CprPayrollDate date)
        {
            return Repo.GetAllWhere((pr) => pr.Date == date);
        }

        public void SetPayrollDate(CprPayrollDate? date)
        {
            //TODO: this needs a proper solution
            _data.UpdateOrgDate(_org, date);
        }
    }
}
