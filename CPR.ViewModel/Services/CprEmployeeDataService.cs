using CPR.Model.Data;
using CPR.Model.Data.Repos;
using CPR.Model.Data.Services;
using CPR.Model.Domain;
using CPR.ViewModel.Services;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CPR.ViewModel.Data.Services
{
    public class CprEmployeeDataService : CprOrgBasedDataService<ICprEmployee>, ICprEmployeeDataService //where T : CprDomainObject?
    {
        protected override CprEmployeeRepo Repo { get; }

        public CprEmployeeDataService(MainVm main, ICprData data) : base(main, data)
        {
            Repo = data.GetEmployeeRepo(_org);
        }

        public void WriteEmployee(ICprEmployee employee)
        {
            //TODO: should these be passed as the configs rather than the actual object?
            CprEmployeeConfig config = new(employee.Name,
                                           employee.Id,
                                           _org.Name,
                                           employee.StartDate,
                                           employee.EndDate,
                                           employee.Salary,
                                           employee.PensionRateEe,
                                           employee.PensionRateEr,
                                           employee.HasStudentLoan);
            _data.Write<CprEmployee>(config);
        }

        public ICprEmployee? GetEmployee(string id)
        {
            return Repo.Get(id);
        }

        public IReadOnlyCollection<ICprEmployee> GetCurrentEmployees()
        {
            if (_org.CurrentPayrollDate is null) return [];
            return Repo.GetAllCurrentEmployees();
        }

        public IReadOnlyCollection<ICprEmployee> GetAllEmployees()
        {
            return Repo.GetAll();
        }
    }
}
