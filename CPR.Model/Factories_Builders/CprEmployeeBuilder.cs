using CPR.Model.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.Model.Factories_Builders
{
    public class CprEmployeeBuilder
    {
        public event Action? CanBuildChanged;

        #region properties
        private string? _name;
        public string? Name
        {
            get => _name;
            set
            {
                if (value == _name) return;
                _name = value;
                UpdateCanBuild();
            }
        }

        private string? _employeeId;
        public string? EmployeeId
        {
            get => _employeeId;
            set
            {
                if (value == _employeeId) return;
                _employeeId = value;
                UpdateCanBuild();
            }
        }

        private string? _monthStart;
        public string? MonthStart
        {
            get => _monthStart;
            set
            {
                if (value == _monthStart) return;
                _monthStart = value;
                UpdateCanBuild();
            }
        }

        private string? _yearStart;
        public string? YearStart
        {
            get => _yearStart;
            set
            {
                if (value == _yearStart) return;
                _yearStart = value;
                UpdateCanBuild();
            }
        }

        private string? _monthEnd;
        public string? MonthEnd
        {
            get => _monthEnd;
            set
            {
                if (value == _monthEnd) return;
                _monthEnd = value;
            }
        }

        private string? _yearEnd;
        public string? YearEnd
        {
            get => _yearEnd;
            set
            {
                if (value == _yearEnd) return;
                _yearEnd = value;
            }
        }

        private double? _salary;
        public double? Salary
        {
            get => _salary;
            set
            {
                if (value == _salary) return;
                _salary = value;
                UpdateCanBuild();
            }
        }

        private double? _pensionRateEe;
        public double? PensionRateEe
        {
            get => _pensionRateEe;
            set
            {
                if (value == _pensionRateEe) return;
                _pensionRateEe = value;
                UpdateCanBuild();
            }
        }

        private double? _pensionRateEr;
        public double? PensionRateEr
        {
            get => _pensionRateEr;
            set
            {
                if (value == _pensionRateEr) return;
                _pensionRateEr = value;
                UpdateCanBuild();
            }
        }

        private bool _hasStudentLoan;
        public bool HasStudentLoan
        {
            get => _hasStudentLoan;
            set
            {
                if (value == _hasStudentLoan) return;
                _hasStudentLoan = value;
            }
        }
        #endregion properties

        public bool CanBuild { get; private set; }

        private void UpdateCanBuild()
        {
            var canBuild = CheckCanBuild();
            if (CanBuild == canBuild) return;
            CanBuild = canBuild;
            CanBuildChanged?.Invoke();
        }

        private bool CheckCanBuild()
        {
            return !string.IsNullOrEmpty(Name) &&
                   !string.IsNullOrEmpty(EmployeeId) &&
                   !string.IsNullOrEmpty(MonthStart) &&
                   !string.IsNullOrEmpty(YearStart) &&
                   CheckValidEndDate() &&
                   Salary is not null &&
                   PensionRateEe is not null &&
                   PensionRateEr is not null;
        }

        private bool CheckValidEndDate()
        {
            //TODO: These validation rules should be in the VM
            if (string.IsNullOrEmpty(MonthEnd) || string.IsNullOrEmpty(YearEnd)) return true;       //End date not set (OK)
            if (string.IsNullOrEmpty(MonthStart) || string.IsNullOrEmpty(YearStart)) return false;  //End date set, but start not (not ok)
            var start = new CprPayrollDate(CprPayrollDate.GetMonth(MonthStart), YearStart);
            var end = new CprPayrollDate(CprPayrollDate.GetMonth(MonthEnd), YearEnd);
            return end > start;                                                                     //End must be after start
        }

        public ICprEmployee? Build(ICprOrganisation org)
        {
            if (!CanBuild) return null;

            var startDate = new CprPayrollDate(Cpr.GetMonth(MonthStart!), YearStart!);
            var endDate = (MonthEnd is not null && YearEnd is not null) 
                ? new CprPayrollDate(Cpr.GetMonth(MonthEnd), YearEnd)
                : null;

            return new CprEmployee(new(Name!, EmployeeId!, org.Name,
                                       startDate!, 
                                       endDate,
                                       Convert.ToDecimal(Salary),
                                       Convert.ToDecimal(PensionRateEe), 
                                       Convert.ToDecimal(PensionRateEr), 
                                       HasStudentLoan));
        }

        public CprEmployeeConfig? GetConfig(ICprOrganisation org)
        {
            if (!CanBuild) return null;

            var startDate = new CprPayrollDate(Cpr.GetMonth(MonthStart!), YearStart!);
            var endDate = (MonthEnd is not null && YearEnd is not null)
                ? new CprPayrollDate(Cpr.GetMonth(MonthEnd), YearEnd)
                : null;

            return new (Name!, EmployeeId!, org.Name,
                        startDate!,
                        endDate,
                        Convert.ToDecimal(Salary),
                        Convert.ToDecimal(PensionRateEe),
                        Convert.ToDecimal(PensionRateEr),
                        HasStudentLoan);
        }
    }
}
