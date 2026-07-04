using CPR.Model;
using CPR.Model.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.ViewModel.VMs
{
    public class EmployeeList : ObservableObject
    {
        public IEnumerable<ICprEmployee> Employees { get; set; } = [];

        private ICprEmployee? _selectedEmployee;
        public ICprEmployee? SelectedEmployee
        {
            get => _selectedEmployee;
            set => SetProperty(value, ref _selectedEmployee, nameof(SelectedEmployee));
        }

        public EmployeeList(IEnumerable<ICprEmployee>? employees=null)
        { 
            if (employees is not null) Employees = employees;
        }
    }
}
