using CPR.Model.Domain;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.Model.Data.Tables
{
    public class CprPayrunTable : CprTable, ICprTable
    {
        public string CreateTableString()
        {
            return """
                CREATE TABLE IF NOT EXISTS Payrun(
                    employee_id         VARCHAR(100)    NOT NULL,
                    organisation_id     VARCHAR(100)    NOT NULL,
                    date                VARCHAR(6)      NOT NULL,
                    gross_monthly       DECIMAL(10,2)   NOT NULL,
                    tax_paid            DECIMAL(10,2)   NOT NULL,
                    ni_paid_ee          DECIMAL(10,2)   NOT NULL,
                    ni_paid_er          DECIMAL(10,2)   NOT NULL,
                    pension_paid_ee     DECIMAL(10,2)   NOT NULL,
                    pension_paid_er     DECIMAL(10,2)   NOT NULL,
                    student_loan_paid   DECIMAL(10,2)   NOT NULL,
                    total_dedns         DECIMAL(10,2)   NOT NULL,
                    total_ee_paid       DECIMAL(10,2)   NOT NULL,
                    net_pay             DECIMAL(10,2)   NOT NULL,
                    PRIMARY KEY (employee_id, organisation_id, date),
                    FOREIGN KEY (employee_id, organisation_id) REFERENCES Employee(id, organisation)
                );
                """;
        }

        public void WriteParameters(SqliteCommand command, ICprConfigurationItem payrunConfig)
        {
            _configItem = payrunConfig;

            command.CommandText = """
                INSERT OR REPLACE INTO Payrun 
                       (employee_id, organisation_id, date, gross_monthly, tax_paid, ni_paid_ee, ni_paid_er, 
                        pension_paid_ee, pension_paid_er, student_loan_paid, total_dedns, total_ee_paid, net_pay) 
                VALUES (@id, @org, @date, @gross, @tax, @niEe, @niEr, @pensEe, @pensEr, @sloan, @dedns, @eePays, @net);
                """;

            command.Parameters.AddWithValue("@id",     GetData("EmployeeId"));
            command.Parameters.AddWithValue("@org",    GetData("Organisation"));
            command.Parameters.AddWithValue("@date",   GetRequiredDate("Date"));
            command.Parameters.AddWithValue("@gross",  GetData("GrossMonthly"));
            command.Parameters.AddWithValue("@tax",    GetData("TaxPaid"));
            command.Parameters.AddWithValue("@niEe",   GetData("NiContribEe"));
            command.Parameters.AddWithValue("@niEr",   GetData("NiContribEr"));
            command.Parameters.AddWithValue("@pensEe", GetData("PensionContribEe"));
            command.Parameters.AddWithValue("@pensEr", GetData("PensionContribEr"));
            command.Parameters.AddWithValue("@sloan",  GetData("StudentLoan"));
            command.Parameters.AddWithValue("@dedns",  GetData("TotalDedns"));
            command.Parameters.AddWithValue("@eePays", GetData("TotalEePays"));
            command.Parameters.AddWithValue("@net",    GetData("NetPay"));
        }

        public string GetDemoData() => string.Empty;
    }
}
