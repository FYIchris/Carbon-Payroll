using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace CPR.Model.Data
{
    public abstract class CprSqlData
    {
        protected static void LogSqlError(SqliteCommand command, SqliteException ex)
        {
            Debug.WriteLine("--- SQLITE ERROR ---");

            Debug.WriteLine($"Error code: {ex.SqliteErrorCode}");
            Debug.WriteLine($"Extended code: {ex.SqliteExtendedErrorCode}");
            Debug.WriteLine($"Message: {ex.Message}");

            Debug.WriteLine("SQL:");
            Debug.WriteLine(command.CommandText);

            Debug.WriteLine("Parameters:");

            foreach (SqliteParameter p in command.Parameters)
            {
                Debug.WriteLine($"{p.ParameterName} = {p.Value ?? "NULL"}");
            }

            Debug.WriteLine("--------------------");
        }
    }
}
