using CPR.Model.Domain;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CPR.Model.Data.Tables
{
    public interface ICprTable
    {
        string CreateTableString();
        void WriteParameters(SqliteCommand command, ICprConfigurationItem data);
        string GetDemoData();
    }

    public abstract class CprTable
    {
        protected ICprConfigurationItem? _configItem;

        protected string GetData(string key)
        {
            if (_configItem is null) throw new NullReferenceException("Data object not set");

            var data = _configItem.GetString(key);

            return data ?? throw new InvalidDataException($"Invalid configuration item passed; key {key} not found");
        }

        protected string? GetNullableDate(string key)
        {
            if (_configItem is null) throw new NullReferenceException("Data object not set");

            return _configItem.GetDateString(key);
        }

        protected string GetRequiredDate(string key)
        {
            if (_configItem is null) throw new NullReferenceException("Data object not set");

            var date = _configItem.GetDateString(key);

            return date ?? throw new InvalidDataException($"Invalid configuration item passed; key {key} not found");
        }
    }
}
