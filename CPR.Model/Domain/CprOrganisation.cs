using CPR.Model.Data.Repos;
using CPR.Model.Data.Services;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace CPR.Model.Domain
{
    public interface ICprOrganisation
    {
        string Name { get; set; }
        bool AnyPayruns { get; }
        ICprEmployeeDataService? EmployeeDataService { get; set; }
        ICprPayrunDataService? PayrunDataService { get; set; }
        CprPayrollDate? CurrentPayrollDate { get; set; }
        IReadOnlySet<CprPayrollDate> AllPayrunDates { get; }
        IReadOnlyDictionary<string, ICprEmployee> AllEmployees { get; }
        IReadOnlyCollection<ICprEmployee> CurrentEmployees { get; }
        IReadOnlyCollection<CprEmployeePayRun>? CurrentPayruns { get; }
        IReadOnlyCollection<CprEmployeePayRun> GetPayrun(CprPayrollDate date);
        bool AddEmployee(ICprEmployee employee);
        void AddPayrun(CprEmployeePayRun payrun);
        bool EmployeeExists(string id);
    }

    public record CprOrganisationConfig(string Name, CprPayrollDate? CurrentPayrollDate) : CprConfigurationItem 
    {
        private Dictionary<string, string> _configs = new()
        {
            { "Name", Name },
            { "CurrentPayrollDate", CurrentPayrollDate?.ToString() ?? string.Empty },
        };

        public override IReadOnlyDictionary<string, string> ConfigurationData { get => _configs; }
    }

    public class CprOrganisation(CprOrganisationConfig config) : ObservableObject, ICprOrganisation
    {
        public string Name { get; set; } = config.Name;

        private CprPayrollDate? _currentPayrollDate = config.CurrentPayrollDate;
        public CprPayrollDate? CurrentPayrollDate
        {
            get => _currentPayrollDate;
            set
            {
                if (value == _currentPayrollDate) return;
                _currentPayrollDate = value;
                UpdatePayrollDate();
            }
        }

        private bool _anyPayruns;
        public bool AnyPayruns
        {
            get => _anyPayruns;
            set
            {
                SetProperty(value, ref _anyPayruns, nameof(AnyPayruns));
            }
        }

        #region data services
        private ICprEmployeeDataService? _employeeDataService;
        public ICprEmployeeDataService? EmployeeDataService 
        {
            get => _employeeDataService;
            set
            {
                _employeeDataService = value;
                if (value is null) return;
                UpdateEmployeeData();
            }
        }

        private ICprPayrunDataService? _payrunDataService;
        public ICprPayrunDataService? PayrunDataService
        {
            get => _payrunDataService;
            set
            {
                _payrunDataService = value;
                if (value is null) return;
                UpdateCurrentPayruns();
                UpdatePayrunDates();
            }
        }

        //private ICprOrgDataService? _orgDataService;
        //public ICprOrgDataService? OrgDataService
        //{
        //    get => _orgDataService;
        //    set => SetProperty(value, ref _orgDataService, nameof(OrgDataService));
        //}
        #endregion data services

        #region collections
        //Data is currently duplicated across many collections. This could be changed to access each collection
        //on-demand resulting in less up-front data loading but perhaps slower individual access.
        private Dictionary<string, ICprEmployee> _allEmployees = [];
        public IReadOnlyDictionary<string, ICprEmployee> AllEmployees
        {
            get => _allEmployees;
            private set
            {
                _allEmployees = new(value);
            }
        }

        private List<ICprEmployee> _currentEmployees = [];
        public IReadOnlyCollection<ICprEmployee> CurrentEmployees
        {
            get => _currentEmployees;
            private set
            {
                _currentEmployees = [.. value];
            }
        }

        private List<CprEmployeePayRun>? _currentPayruns = [];
        public IReadOnlyCollection<CprEmployeePayRun>? CurrentPayruns
        {
            get => _currentPayruns;
            private set
            {
                if (value == _currentPayruns) return;
                _currentPayruns = value is null ? null : [.. value];
                OnPropertyChanged(nameof(CurrentPayruns));
                UpdatePayrunDates();
            }
        }

        private HashSet<CprPayrollDate> _allPayrunDates = [];
        public IReadOnlySet<CprPayrollDate> AllPayrunDates 
        { 
            get => _allPayrunDates;
            set
            {
                _allPayrunDates = [.. value];
                OnPropertyChanged(nameof(AllPayrunDates));
                UpdateAnyPayruns();
            }
        }
        #endregion collections

        public bool EmployeeExists(string id)
        {
            return AllEmployees.ContainsKey(id);
        }

        #region update methods
        private void UpdateEmployeeData()
        {
            UpdateAllEmployees();
            UpdateCurrentEmployees();
            UpdateCurrentPayruns();
        }

        private void UpdatePayrollDate()
        {
            if (_payrunDataService is not null)
            {
                _payrunDataService.SetPayrollDate(CurrentPayrollDate);
            }
            else
            {
                //TODO: error message/handling
            }
            UpdateCurrentEmployees();
            UpdateCurrentPayruns();
        }

        private void UpdateAllEmployees()
        {
            if (_employeeDataService is null) return; //TODO error handling
            var employees = _employeeDataService.GetAllEmployees();
            AllEmployees = employees.ToDictionary(k => k.Id, v => v);
        }

        private void UpdateCurrentEmployees()
        {
            if (_employeeDataService is null) return; //TODO error handling
            CurrentEmployees = _employeeDataService.GetCurrentEmployees();
        }

        private void UpdateCurrentPayruns()
        {
            if (_payrunDataService is null) return; //TODO error handling
            CurrentPayruns = _payrunDataService.GetCurrentPayruns();
        }
        private void UpdatePayrunDates()
        {
            if (_payrunDataService is null) return; //TODO error handling
            AllPayrunDates = _payrunDataService.GetAllPayrunDates();
        }

        private void UpdateAnyPayruns()
        {
            AnyPayruns = AllPayrunDates.Any();
        }
        #endregion update methods

        public bool AddEmployee(ICprEmployee employee)
        {
            if (AllEmployees.ContainsKey(employee.Id)
                    || _employeeDataService is null) return false;

            _allEmployees[employee.Id] = employee;
            if (IsCurrentEmployee(employee))
            {
                _currentEmployees.Add(employee);
            }
            _employeeDataService.WriteEmployee(employee);
            return true;
        }

        public void AddPayrun(CprEmployeePayRun payrun)
        {
            if (_payrunDataService is null) return;

            _payrunDataService.WritePayrun(payrun);

            CurrentPayruns = _payrunDataService.GetCurrentPayruns();
        }

        private bool IsCurrentEmployee(ICprEmployee employee)
        {
            if (CurrentPayrollDate is null || employee.StartDate > CurrentPayrollDate)
            {
                return false;
            }

            if (employee.EndDate is not null && employee.EndDate < CurrentPayrollDate)
            {
                return false;
            }

            return true;
        }

        public IReadOnlyCollection<CprEmployeePayRun> GetPayrun(CprPayrollDate date)
        {
            if (_payrunDataService is null) return [];
            return _payrunDataService.GetPayrun(date);
        }
    }
}