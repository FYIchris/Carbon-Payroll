using CPR.Model.Domain;
using CPR.ViewModel.Commands;
using CPR.ViewModel.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace CPR.ViewModel.VMs
{
    public class ViewPayrollVm : ViewModelBase
    {
        public ICprCommand ViewPayslipCommand { get; }

        private readonly ICprOrganisation _organisation;

        private ObservableCollection<CprPayrollDate> _dateList;
        public ObservableCollection<CprPayrollDate> DateList 
        { 
            get => _dateList;
            private set => SetProperty(value, ref _dateList, nameof(DateList));
        }

        private ObservableCollection<CprEmployeePayRun> _currentPayrun;
        public ObservableCollection<CprEmployeePayRun> CurrentPayrun
        { 
            get => _currentPayrun;
            set
            {
                SetProperty(value, ref _currentPayrun, nameof(CurrentPayrun));
            }
        }

        private CprPayrollDate? _payrollDate;
        public CprPayrollDate? PayrollDate 
        {
            get => _payrollDate;
            set
            {
                if (SetProperty(value, ref _payrollDate, nameof(PayrollDate)))
                {
                    UpdateCurrentPayrun();
                }
            }
        }

        private CprEmployeePayRun? _selectedEmployee;
        public CprEmployeePayRun? SelectedEmployee
        {
            get => _selectedEmployee;
            set
            {
                if (SetProperty(value, ref _selectedEmployee, nameof(SelectedEmployee)))
                {
                    CanViewPayslip = value is not null;
                }
            }
        }

        private bool _canViewPayslip;
        public bool CanViewPayslip
        {
            get => _canViewPayslip;
            set
            {
                if (SetProperty(value, ref _canViewPayslip, nameof(CanViewPayslip)))
                {
                    ViewPayslipCommand.UpdateCanExecute();
                }
            }
        }

        public ViewPayrollVm(CprNavigationService<ViewPayslipVm> navViewPayslip, 
                             ICprOrganisation org,
                             IServiceProvider provider)
            : base(provider)
        {
            ViewPayslipCommand = new CprCommand(()=> navViewPayslip.Navigate(SelectedEmployee), _=> CanViewPayslip);

            _organisation  = org;
            _payrollDate   = org.CurrentPayrollDate;
            _currentPayrun = new 
                ObservableCollection<CprEmployeePayRun>(org.CurrentPayruns ?? []);
            _dateList = new
                ObservableCollection<CprPayrollDate>(org.AllPayrunDates ?? Enumerable.Empty<CprPayrollDate>());
        }

        private void UpdateCurrentPayrun()
        {
            if (PayrollDate is null) { CurrentPayrun = []; return; } //TODO: this but better X(
            CurrentPayrun = new
                ObservableCollection<CprEmployeePayRun>(_organisation.GetPayrun(PayrollDate) ?? []);
        }
    }
}
