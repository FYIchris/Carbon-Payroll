using CPR.Model.Domain;
using CPR.Model.Factories_Builders;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.Model.Data.Tables
{
    public class CprEmployeeTable : CprTable, ICprTable
    {
        public string CreateTableString()
        {
            return """
                CREATE TABLE IF NOT EXISTS Employee(
                    id                  VARCHAR(100)    NOT NULL,
                    organisation        VARCHAR(100)    NOT NULL,
                    name                VARCHAR(250)    NOT NULL,
                    start_date          VARCHAR(6)      NOT NULL,
                    end_date            VARCHAR(6),
                    salary              DECIMAL(10,2)   NOT NULL CHECK (salary >= 0),
                    pension_rate_ee     DECIMAL(2,4)    NOT NULL CHECK (pension_rate_ee >= 0),
                    pension_rate_er     DECIMAL(2,4)    NOT NULL CHECK (pension_rate_er >= 0),
                    student_loan_flag   INTEGER,
                    PRIMARY KEY (id, organisation),
                    FOREIGN KEY (organisation) REFERENCES Organisation(id)
                );
                """;
        }

        public void WriteParameters(SqliteCommand command, ICprConfigurationItem employeeConfig)
        {
            _configItem = employeeConfig;

            command.CommandText = """
                INSERT INTO Employee 
                       (id, organisation, name, start_date, end_date, salary, pension_rate_ee, pension_rate_er, student_loan_flag) 
                VALUES (@id, @org, @name, @startDate, @endDate, @salary, @pensionEe, @pensionEr, @studentLoan);
                """;

            var endDate = GetNullableDate("EndDate");

            command.Parameters.AddWithValue("@name",        GetData("Name"));
            command.Parameters.AddWithValue("@id",          GetData("EmployeeId"));
            command.Parameters.AddWithValue("@org",         GetData("OrganisationId"));
            command.Parameters.AddWithValue("@startDate",   GetRequiredDate("StartDate"));
            command.Parameters.AddWithValue("@endDate",     endDate is null ? (object)DBNull.Value : endDate);
            command.Parameters.AddWithValue("@salary",      GetData("Salary"));
            command.Parameters.AddWithValue("@pensionEe",   GetData("PensionRateEe"));
            command.Parameters.AddWithValue("@pensionEr",   GetData("PensionRateEr"));
            command.Parameters.AddWithValue("@studentLoan", GetData("HasStudentLoan"));
        }

        public string GetDemoData()
        {
            return """
                INSERT INTO Employee 
                       (id, organisation, name, start_date, end_date, salary, pension_rate_ee, pension_rate_er, student_loan_flag) 
                VALUES ('EE001', 'ABC Corp.', 'Bob Jones', '202001', NULL, 50000, 5, 3, false),
                       ('EE002', 'ABC Corp.', 'Alice Smith', '201004', 202005, 35000, 3, 3, true);
                """;
        }
    }
}
