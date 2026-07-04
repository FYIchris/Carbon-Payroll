using CPR.Model.Data;
using CPR.Model.Factories_Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.Model.Domain
{
    public interface ICprEmployee
    {
        string Name { get; set; }
        string Id { get; }
        CprPayrollDate StartDate { get; set; }
        CprPayrollDate? EndDate { get; set; }
        decimal Salary { get; set; }
        decimal PensionRateEe { get; set; }
        decimal PensionRateEr { get; set; }
        bool HasStudentLoan { get; set; }
    }

    public record CprEmployeeConfig(string Name,
                                    string EmployeeId,
                                    string OrganisationId,
                                    CprPayrollDate StartDate,
                                    CprPayrollDate? EndDate,
                                    decimal Salary,
                                    decimal PensionRateEe,
                                    decimal PensionRateEr,
                                    bool HasStudentLoan)
        : CprConfigurationItem
    {
        private readonly Dictionary<string, string> _configs = new()
        {
            { "Name",           Name                                },
            { "EmployeeId",     EmployeeId                          },
            { "OrganisationId", OrganisationId                      },
            { "StartDate",      StartDate.ToString()                },
            { "EndDate",        EndDate?.ToString() ?? string.Empty },
            { "Salary",         Convert.ToString(Salary)            },
            { "PensionRateEe",  Convert.ToString(PensionRateEe)     },
            { "PensionRateEr",  Convert.ToString(PensionRateEr)     },
            { "HasStudentLoan", Convert.ToString(HasStudentLoan)    },
        };

        public override IReadOnlyDictionary<string, string> ConfigurationData { get => _configs; }
    }

    public class CprEmployee(CprEmployeeConfig config) : ICprEmployee
    {
        public string Name { get; set; } = config.Name;
        public string Id { get; } = config.EmployeeId;
        public CprPayrollDate StartDate { get; set; } = config.StartDate;
        public CprPayrollDate? EndDate { get; set; } = config.EndDate;
        public decimal Salary { get; set; } = config.Salary;
        public decimal PensionRateEe { get; set; } = config.PensionRateEe;
        public decimal PensionRateEr { get; set; } = config.PensionRateEr;
        public bool HasStudentLoan { get; set; } = config.HasStudentLoan;
    }
}
