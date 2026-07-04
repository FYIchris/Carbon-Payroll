using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.Model.Domain
{
    public record CprEmployeePayRun(string EmployeeId,
                                    string EmployeeName,
                                    string Organisation,
                                    CprPayrollDate Date,
                                    decimal GrossMonthly,
                                    decimal TaxPaid,
                                    decimal NiContribEe,
                                    decimal NiContribEr,
                                    decimal PensionContribEe,
                                    decimal PensionContribEr,
                                    decimal StudentLoan,
                                    decimal TotalDedns,
                                    decimal TotalEePays,
                                    decimal NetPay)
        : CprConfigurationItem 
    {
        private readonly Dictionary<string, string> _configs = new()
        {
            { "EmployeeName",     EmployeeName                       },
            { "EmployeeId",       EmployeeId                         },
            { "Organisation",     Organisation                       },
            { "Date",             Date.ToString()                    },
            { "GrossMonthly",     Convert.ToString(GrossMonthly)     },
            { "TaxPaid",          Convert.ToString(TaxPaid)          },
            { "NiContribEe",      Convert.ToString(NiContribEe)      },
            { "NiContribEr",      Convert.ToString(NiContribEr)      },
            { "PensionContribEe", Convert.ToString(PensionContribEe) },
            { "PensionContribEr", Convert.ToString(PensionContribEr) },
            { "StudentLoan",      Convert.ToString(StudentLoan)      },
            { "TotalDedns",       Convert.ToString(TotalDedns)       },
            { "TotalEePays",      Convert.ToString(TotalEePays)      },
            { "NetPay",           Convert.ToString(NetPay)           },
        };

        public override IReadOnlyDictionary<string, string> ConfigurationData { get => _configs; }
    }
}
