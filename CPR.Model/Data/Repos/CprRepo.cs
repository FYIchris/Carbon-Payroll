using CPR.Model.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.Model.Data.Repos
{
    public interface ICprRepo<T>
    {
        T? Get(string id);
        IReadOnlyCollection<T> GetAll();
        IReadOnlyCollection<T> GetAllWhere(Predicate<T> predicate);
    }

    public abstract class CprRepo(string connectionString) : CprDataReader
    {
        protected string _connectionString = connectionString;

        protected static string GetString(object? data)
        {
            var str = Convert.ToString(data);
            return str is not null ? str : string.Empty;
        }

        protected static decimal GetDecimal(object? data)
        {
            return Convert.ToDecimal(data);
        }

        protected static bool GetBool(object? data)
        {
            return Convert.ToBoolean(data);
        }

        protected static CprPayrollDate? GetNullableDate(object? data)
        {
            return CprPayrollDate.GetDate(GetString(data));
        }

        protected static CprPayrollDate GetRequiredDate(object? data)
        {
            var date = CprPayrollDate.GetDate(GetString(data));
            return date ?? throw new ArgumentException($"Invalid data: {data}");
        }
    }
}
