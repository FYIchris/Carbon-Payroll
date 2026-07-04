using CPR.Model.Data.Repos;
using CPR.Model.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.Model.Data.Services
{
    public interface ICprEmployeeDataService //where T : CprDomainObject
    {
        IReadOnlyCollection<ICprEmployee> GetAllEmployees();
        IReadOnlyCollection<ICprEmployee> GetCurrentEmployees();
        void WriteEmployee(ICprEmployee employee);
    }
}
