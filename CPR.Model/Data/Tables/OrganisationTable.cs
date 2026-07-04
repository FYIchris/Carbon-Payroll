using CPR.Model.Domain;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.Model.Data.Tables
{
    public class CprOrganisationTable : CprTable, ICprTable
    {
        public string CreateTableString()
        {
            return """
                CREATE TABLE IF NOT EXISTS Organisation(
                    id VARCHAR(100) PRIMARY KEY UNIQUE,
                    payroll_date VARCHAR(6)
                );
                """;
        }

        public void WriteParameters(SqliteCommand command, ICprConfigurationItem organisationConfig)
        {
            _configItem = organisationConfig;

            command.CommandText = """
                INSERT INTO Organisation 
                       (id, payroll_date)
                VALUES (@id, @payrollDate)
                """;

            var date = GetNullableDate("CurrentPayrollDate");

            command.Parameters.AddWithValue("@id", GetData("Name"));
            command.Parameters.AddWithValue("@payrollDate", date is null ? (object)DBNull.Value : date);
        }

        public string GetDemoData()
        {
            return """
                INSERT INTO Organisation 
                       (id, payroll_date)
                VALUES ('ABC Corp.', '202004')
                """;
        }
    }
}
