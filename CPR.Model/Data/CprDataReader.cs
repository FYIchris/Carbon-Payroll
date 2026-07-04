using CPR.Model.Domain;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.Model.Data
{
    public abstract class CprDataReader : CprSqlData
    {
        protected static List<Dictionary<string, object>> ReadDataRows(string connectionString, 
                                                                       string query,
                                                                       List<object> values)
        {
            List<Dictionary<string, object>> data = [];

            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            //Add values
            using var command = new SqliteCommand(query, connection);
            for (int i=0; i < values.Count; i++)
            {
                command.Parameters.AddWithValue($"@val{i}", values[i]);
            }

            //Execute
            try
            {
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    var row = new Dictionary<string, object>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        row[reader.GetName(i)] = reader.GetValue(i);
                    }
                    data.Add(row);
                }
                return data;
            }
            catch (SqliteException ex)
            {
                LogSqlError(command, ex);
                throw;
            }
        }
    }
}
