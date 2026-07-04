using CPR.Model.Data;
using CPR.Model.Domain;
using CPR.ViewModel.Commands;
using CPR.ViewModel.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;

namespace CPR.ViewModel.VMs
{
    public class ManageEmployeesVm : ViewModelBase
    {
        public ICprOrganisation Organisation { get; }
        public EmployeeList EmployeeList { get; set; }

        private bool _canManageEmployee;
        public bool CanManageEmployee
        {
            get => _canManageEmployee;
            private set 
            { 
                if (SetProperty(value, ref _canManageEmployee, nameof(CanManageEmployee))) 
                { 
                    ManageEmployeeCommand.UpdateCanExecute(); 
                }
            }
        }

        public ICprCommand CreateEmployeeCommand { get; }
        public ICprCommand ManageEmployeeCommand { get; }

        public ManageEmployeesVm(ICprOrganisation org,
                                 CprNavigationService<CreateEmployeeVm> navCreateEmployee,
                                 CprNavigationService<ManageEmployeeVm> navManageEmployee,
                                 IServiceProvider provider)
            : base(provider)
        {
            Organisation = org;

            EmployeeList = new EmployeeList(org.AllEmployees.Values);

            CreateEmployeeCommand = new CprCommand(() => navCreateEmployee.Navigate(org)); //TODO: dep-inject or factory
            ManageEmployeeCommand = new CprCommand(() => navManageEmployee.Navigate()); //TODO: dep-inject or factory
        }
    }
}
