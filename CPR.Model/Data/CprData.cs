using CPR.Model.Data.Repos;
using CPR.Model.Data.Tables;
using CPR.Model.Domain;
using CPR.Model.Domain.PayrollRun;
using Microsoft.Data.Sqlite;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics;
using System.Text;

namespace CPR.Model.Data
{
    public interface ICprData
    {
        void Write<T>(ICprConfigurationItem config);
        CprOrganisationRepo GetOrganisationRepo();
        CprEmployeeRepo GetEmployeeRepo(ICprOrganisation organisation);
        CprPayrunRepo GetPayrunRepo(ICprOrganisation organisation);
        void UpdateOrgDate(ICprOrganisation org, CprPayrollDate? date);
        void DeletePayrun(ICprOrganisation org, CprPayrollDate date);
        void CreateDemoData();
    }

    public record CprTableData()
    {
        public IReadOnlyDictionary<Type, ICprTable> Tables =
            new Dictionary<Type, ICprTable>
            {
                { typeof(CprOrganisation),   new CprOrganisationTable() },
                { typeof(CprEmployee),       new CprEmployeeTable() },
                { typeof(CprEmployeePayRun), new CprPayrunTable() },
            };
    }

    //Central class for organising database methods. Possible god class.
    public class CprData : CprSqlData, ICprData
    {
        private readonly string _connectionString;

        private readonly IReadOnlyDictionary<Type, ICprTable> _tables;

        public CprData(CprTableData tableData)
        {
            var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CprDatabase.db");
            _connectionString = $"Data Source={dbPath}";
            _tables = tableData.Tables;

            InitialiseDatabase();
        }

        private void InitialiseDatabase()
        {
            Batteries.Init();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            //Create tables (if don't exist)                   
            foreach (var table in _tables.Values)
            {
                using var command = new SqliteCommand(table.CreateTableString(), connection);
                try
                {
                    command.ExecuteNonQuery();
                }
                catch (SqliteException ex)
                {
                    LogSqlError(command, ex);
                    throw;
                }
            }
        }

        public CprOrganisationRepo GetOrganisationRepo()
        {
            return new CprOrganisationRepo(_connectionString);
        }

        public CprEmployeeRepo GetEmployeeRepo(ICprOrganisation organisation)
        {
            return new CprEmployeeRepo(_connectionString, organisation); //TODO: error handling
        }

        public CprPayrunRepo GetPayrunRepo(ICprOrganisation organisation)
        {
            return new CprPayrunRepo(_connectionString, organisation);
        }

        public void Write<T>(ICprConfigurationItem config) //TODO: introduce transactions
        {
            if (_tables.TryGetValue(typeof(T), out var table))
            {
                WriteSql(table.WriteParameters, config);
            }
            else
            {
                throw new InvalidOperationException(); //TODO: write error message
            }
        }

        public void UpdateOrgDate(ICprOrganisation org, CprPayrollDate? date)
        {
            //temp method until a proper solution is developed
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                    UPDATE Organisation
                    SET payroll_date = @date
                    WHERE id = @id
                """;
            command.Parameters.AddWithValue("@date", date is null ? (object)DBNull.Value : date.ToString());
            command.Parameters.AddWithValue("@id", org.Name);
            command.ExecuteNonQuery();
        }

        public void DeletePayrun(ICprOrganisation org, CprPayrollDate date)
        {
            //Another temp method, just for the purposes of writing payruns (since current need to be deleted before)
            //TODO: this but properly
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Payrun WHERE organisation_id IS @org AND date IS @date";
            command.Parameters.AddWithValue("@org", org.Name);
            command.Parameters.AddWithValue("@date", date.ToString());
            command.ExecuteNonQuery();
        }

        private void WriteSql(Action<SqliteCommand, ICprConfigurationItem> setCommand, 
                              ICprConfigurationItem param)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            setCommand(command, param);
            try
            {
                command.ExecuteNonQuery();
            }
            catch (SqliteException ex)
            {
                LogSqlError(command, ex);
                throw;
            }
        }

        public void CreateDemoData()
        {
            foreach (var table in _tables.Values) 
            {
                var query = table.GetDemoData();
                using var connection = new SqliteConnection(_connectionString);
                connection.Open();
                using var command = new SqliteCommand(query, connection);
                try
                {
                    command.ExecuteNonQuery();
                }
                catch (SqliteException ex)
                {
                    LogSqlError(command, ex);
                    throw;
                }
            }            
        }
    }    
}
