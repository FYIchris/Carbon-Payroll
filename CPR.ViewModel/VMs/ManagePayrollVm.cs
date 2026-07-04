using CPR.Model.Domain;
using CPR.Model;
using CPR.ViewModel.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using CPR.ViewModel.Services;
using CPR.Model.Domain.PayrollRun;

namespace CPR.ViewModel.VMs
{
    public class ManagePayrollVm : ViewModelBase
    {
        private readonly ICprOrganisation _organisation;

        private readonly CprPayrollRun _payrollRun = new();

        #region commands
        public ICprCommand ClearPayrollDateCommand { get; }
        public ICprCommand SetPayrollDateCommand { get; }

        public ICprCommand RunPayrollCommand { get; }
        public ICprCommand ViewPayrollCommand { get; }
        #endregion commands

        #region fields

        private bool _canRunPayroll;
        public bool CanRunPayroll
        { 
            get => _canRunPayroll;
            private set
            {
                if (SetProperty(value, ref _canRunPayroll, nameof(CanRunPayroll)))
                {
                    RunPayrollCommand.UpdateCanExecute();
                }
            }
        }

        private bool _payrollDateSet;
        public bool PayrollDateSet
        {
            get => _payrollDateSet;
            private set
            {
                if (SetProperty(value, ref _payrollDateSet, nameof(PayrollDateSet)))
                {
                    ClearPayrollDateCommand.UpdateCanExecute();
                    UpdateCanRunPayroll();
                }
            }
        }

        private bool _payrollDateSelected;
        public bool PayrollDateSelected
        {
            get => _payrollDateSelected;
            private set
            {
                if (SetProperty(value, ref _payrollDateSelected, nameof(PayrollDateSelected)))
                {
                    SetPayrollDateCommand.UpdateCanExecute();
                }
            }
        }

        private bool _canViewPayroll;
        public bool CanViewPayroll
        {
            get => _canViewPayroll;
            private set
            {
                if (SetProperty(value, ref _canViewPayroll, nameof(CanViewPayroll)))
                {
                    ViewPayrollCommand.UpdateCanExecute();
                }
            }
        }

        private string? _selectedMonth;
        public string? SelectedMonth
        {
            get => _selectedMonth;
            set 
            { 
                if (SetProperty(value, ref _selectedMonth, nameof(SelectedMonth)))
                {
                    UpdatePayrollDateSelected(); 
                }
            }
        }

        private string? _selectedYear;
        public string? SelectedYear
        {
            get => _selectedYear;
            set 
            { 
                if (SetProperty(value, ref _selectedYear, nameof(SelectedYear)))
                {
                    UpdatePayrollDateSelected(); 
                } 
            }
        }        

        private CprPayrollDate? _currentPayrollDate;
        public CprPayrollDate? CurrentPayrollDate
        {
            get => _currentPayrollDate;
            private set
            {
                if (SetProperty(value, ref _currentPayrollDate, nameof(CurrentPayrollDate)))
                {
                    _organisation.CurrentPayrollDate = value;
                    UpdatePayrollDateSet();
                }
            }
        }
        #endregion fields

        public ManagePayrollVm(ICprOrganisation org, 
                               CprNavigationService<ViewPayrollVm> navViewPayroll, 
                               IServiceProvider provider) 
            : base(provider)
        {
            _organisation = org;

            //TODO: command factory
            SetPayrollDateCommand = new CprCommand(() => SetPayrollDate(), _ => PayrollDateSelected);
            ClearPayrollDateCommand = new CprCommand(() => CurrentPayrollDate = null, _ => PayrollDateSet);

            RunPayrollCommand = new CprCommand(() => { _payrollRun.Run(org); UpdateCanViewPayroll(); }, _ => CanRunPayroll);
            ViewPayrollCommand = new CprCommand(()=> navViewPayroll.Navigate(org), _ => CanViewPayroll);

            CurrentPayrollDate = org.CurrentPayrollDate;

            UpdatePayrollDateSet();
            UpdateCanRunPayroll();
            UpdateCanViewPayroll();
        }

        #region update methods
        private void UpdatePayrollDateSelected()
        {
            PayrollDateSelected = !(SelectedMonth is null || SelectedYear is null);
        }

        private void UpdatePayrollDateSet()
        {
            PayrollDateSet = CurrentPayrollDate is not null;
        }

        private void UpdateCanRunPayroll()
        {
            CanRunPayroll = CurrentPayrollDate is not null && _organisation.CurrentEmployees.Count > 0;
        }

        private void SetPayrollDate()
        {
            if (SelectedMonth is null || SelectedYear is null) return; //TODO: error logging?
            CurrentPayrollDate = new(Enum.Parse<Cpr.Month>(SelectedMonth), SelectedYear);
        }

        private void UpdateCanViewPayroll()
        {
            CanViewPayroll = _organisation.AnyPayruns;
        }
        #endregion update methods
    }
}
