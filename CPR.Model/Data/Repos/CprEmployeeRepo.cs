using CPR.Model.Domain;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.Model.Data.Repos
{
    public class CprEmployeeRepo : CprRepo, ICprRepo<ICprEmployee>
    {
        private readonly ICprOrganisation _org;

        public CprEmployeeRepo(string connectionString, ICprOrganisation organisation) : base(connectionString) 
        { 
            _org = organisation;
        }

        public ICprEmployee? Get(string employeeId)
        {
            var query = "SELECT * FROM Employee WHERE organisation IS @val0 AND name IS @val1 LIMIT 1";
            var values = new List<object>
            {
                _org.Name,
                employeeId
            };
            return GetEmployees(query, values).FirstOrDefault();
        }

        public IReadOnlyCollection<ICprEmployee> GetAll()
        {
            var query = "SELECT * FROM Employee WHERE organisation IS @val0";
            var values = new List<object>
            {
                _org.Name
            };
            return GetEmployees(query, values);
        }

        public IReadOnlyCollection<ICprEmployee> GetAllWhere(Predicate<ICprEmployee> predicate)
        {
            var employees = GetAllEmployees();
            foreach (var employee in employees)
            {
                if (!predicate(employee)) employees.Remove(employee);
            }
            return employees;
        }

        public IReadOnlyList<ICprEmployee> GetAllCurrentEmployees()
        {
            var currentDate = _org.CurrentPayrollDate.ToString(); //TODO: error handling
            if (string.IsNullOrEmpty(currentDate)) return [];
            var query = """
                SELECT * FROM Employee 
                    WHERE organisation IS @val0
                        AND start_date <= @val1
                        AND (end_date IS NULL OR @val2 <= end_date)
                """;
            var values = new List<object>
            {
                _org.Name,
                currentDate,
                currentDate
            };
            return GetEmployees(query, values);
        }

        private List<ICprEmployee> GetAllEmployees()
        {
            var query = "SELECT * FROM Employee WHERE organisation IS @val0";
            var values = new List<object>
            {
                _org.Name
            };
            return GetEmployees(query, values);
        }

        private List<ICprEmployee> GetEmployees(string query, List<object> values)
        {
            var employeeData = ReadDataRows(_connectionString, query, values);
            return [.. employeeData.Select(x => CreateEmployee(x))];
        }

        private ICprEmployee CreateEmployee(Dictionary<string, object> data)
        {
            var name      = GetString(data["name"]);
            var id        = GetString(data["id"]);
            var org       = GetString(data["organisation"]);
            var startDate = GetRequiredDate(data["start_date"]);
            var endDate   = GetNullableDate(data["end_date"]);
            var salary    = GetDecimal(data["salary"]);
            var pensionEe = GetDecimal(data["pension_rate_ee"]);
            var pensionEr = GetDecimal(data["pension_rate_er"]);
            var sloan     = GetBool(data["student_loan_flag"]);

            return new CprEmployee(new(name, id, org, startDate, endDate, salary, pensionEe, pensionEr, sloan));
        }
    }
}
