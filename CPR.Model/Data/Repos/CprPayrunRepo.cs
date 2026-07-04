using CPR.Model.Domain;
using CPR.Model.Domain.PayrollRun;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CPR.Model.Data.Repos
{
    public class CprPayrunRepo : CprRepo, ICprRepo<CprEmployeePayRun>
    {
        private readonly ICprOrganisation _org;

        public CprPayrunRepo(string connectionString, ICprOrganisation organisation) : base(connectionString)
        {
            _org = organisation;
        }

        public CprEmployeePayRun? Get(string payrunId) //Date (YYYYMM) + employee id. TODO: improve this
        {
            var date = payrunId[0..6];
            var empId = payrunId[6..^0];

            var query = """
                SELECT * FROM Payrun WHERE organisation_id IS @val0 AND 
                                           employee_id IS @val1 AND
                                           date IS @val2 
                                           LIMIT 1
                """;

            var values = new List<object>
            {
                _org.Name,
                empId,
                date,
            };

            return GetPayrun(query, values).FirstOrDefault();
        }

        public IReadOnlyCollection<CprEmployeePayRun> GetAll()
        {
            return GetAllPayruns();
        }

        public IReadOnlyCollection<CprEmployeePayRun> GetAllWhere(Predicate<CprEmployeePayRun> predicate)
        {
            //TODO: Not very efficient, can be improved
            var payruns = GetAllPayruns();
            foreach (var payrun in payruns)
            {
                if (!predicate(payrun)) payruns.Remove(payrun);
            }
            return payruns;
        }

        public IReadOnlySet<CprPayrollDate> GetAllPayrunDates()
        {
            var query = "SELECT DISTINCT date FROM Payrun WHERE organisation_id IS @val0";

            var values = new List<object>
            {
                _org.Name,
            };

            var dates = ReadDataRows(_connectionString, query, values);
            return dates.Select(x => GetRequiredDate(x["date"])).ToHashSet();
        }

        private List<CprEmployeePayRun> GetAllPayruns()
        {
            var query = "SELECT * FROM Payrun WHERE organisation_id IS @val0";
            var values = new List<object> { _org.Name };
            return GetPayrun(query, values);
        }

        private List<CprEmployeePayRun> GetPayrun(string query, List<object> values)
        {
            var employeeData = ReadDataRows(_connectionString, query, values);
            return [.. employeeData.Select(x => CreatePayrun(x))];
        }

        private CprEmployeePayRun CreatePayrun(Dictionary<string, object> data)
        {   
            //TODO: error handling
            var empId  = GetString(data["employee_id"]);
            var name   = _org.AllEmployees[empId].Name;
            var org    = GetString(data["organisation_id"]);
            var date   = GetRequiredDate(data["date"]);
            var gross  = GetDecimal(data["gross_monthly"]);
            var tax    = GetDecimal(data["tax_paid"]);
            var niEe   = GetDecimal(data["ni_paid_ee"]);
            var niEr   = GetDecimal(data["ni_paid_er"]);
            var pensEe = GetDecimal(data["pension_paid_ee"]);
            var pensEr = GetDecimal(data["pension_paid_er"]);
            var sloan  = GetDecimal(data["student_loan_paid"]);
            var dedns  = GetDecimal(data["total_dedns"]);
            var eePay  = GetDecimal(data["total_ee_paid"]);
            var net    = GetDecimal(data["net_pay"]);

            return new(empId, name, org, date, gross, tax, niEe, niEr, pensEe, pensEr, sloan, dedns, eePay, net);
        }
    }
}
