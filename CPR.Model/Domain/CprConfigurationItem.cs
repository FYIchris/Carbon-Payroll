using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CPR.Model.Domain
{
    public interface ICprConfigurationItem
    {
        string? GetString(string dataKey);
        string? GetDateString(string dateKey);
    }

    public abstract record CprConfigurationItem : ICprConfigurationItem
    {
        public abstract IReadOnlyDictionary<string, string> ConfigurationData { get; }

        public string? GetString(string dataKey)
        {
            if (ConfigurationData.TryGetValue(dataKey, out var data))
            {
                return data;
            }
            return null;
        }

        public string? GetDateString(string dateKey)
        {
            if (ConfigurationData.TryGetValue(dateKey, out var dateStr))
            {
                return CprPayrollDate.ValidDateString(dateStr) 
                    ? dateStr 
                    : null;
            }
            return null;
        }
    }
}
