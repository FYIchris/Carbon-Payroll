using CPR.Model.Data;
using CPR.Model.Domain;
using CPR.Model.Factories_Builders;
using CPR.ViewModel.Commands;
using CPR.ViewModel.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace CPR.ViewModel.VMs
{
    public class CreateEmployeeVm : ViewModelBase
    {
        public string OrganisationName { get; }

        private readonly ICprOrganisation _organisation;

        private readonly CprEmployeeBuilder _employeeBuilder = new();
        public ICprCommand OkCommand { get; }

        private bool _validDetails;
        public bool ValidDetails
        {
            get => _validDetails;
            set 
            { 
                if (!SetProperty(value, ref _validDetails, nameof(ValidDetails))) return;
                OkCommand.UpdateCanExecute();
            }
        }

        #region inputs
        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set 
            { 
                if (!SetProperty(value, ref _name, nameof(Name))) return;
                if (value.Length <= 255)
                {
                    _employeeBuilder.Name = value;
                    NameError = string.Empty;
                }
                else
                {
                    _employeeBuilder.Name = string.Empty;
                    NameError = "Please enter the employee's name (max 255 characters)"; //TODO: replace hard-coded error msgs with config
                }
            }
        }

        private string _id = string.Empty;
        public string Id
        {
            get => _id;
            set 
            { 
                if (!SetProperty(value, ref _id, nameof(Id))) return;               
                if (value.Length > 100)
                {
                    IdError = "Please enter an ID for the employee (max 100 characters)";
                    return;
                }
                if (_organisation.EmployeeExists(value)) 
                {
                    IdError = "An employee with that ID already exists";
                    return;
                }
                IdError = string.Empty;
                _employeeBuilder.EmployeeId = value;
            }
        }

        private string _salary = string.Empty;
        public string Salary
        {
            get => _salary;
            set 
            { 
                if (!SetProperty(value, ref _salary, nameof(Salary))) return;
                if (InputValidation.ValidateAsMonetaryAmount(value, out double result))
                {
                    _employeeBuilder.Salary = result;
                    SalaryError = string.Empty;
                }                
                else 
                {
                    _employeeBuilder.Salary = null;
                    SalaryError = "Please enter a monetary value"; 
                }
            }
        }

        private string _selectedMonthStart = string.Empty;
        public string SelectedMonthStart
        {
            get => _selectedMonthStart;
            set
            {
                if (!SetProperty(value, ref _selectedMonthStart, nameof(SelectedMonthStart))) return;
                _employeeBuilder.MonthStart = value;
            }
        }

        private string _selectedYearStart = string.Empty;
        public string SelectedYearStart
        {
            get => _selectedYearStart;
            set
            {
                if (!SetProperty(value, ref _selectedYearStart, nameof(SelectedYearStart))) return;
                _employeeBuilder.YearStart = value;
            }
        }

        private string _selectedMonthEnd = string.Empty;
        public string SelectedMonthEnd
        {
            get => _selectedMonthEnd;
            set
            {
                if (!SetProperty(value, ref _selectedMonthEnd, nameof(SelectedMonthEnd))) return;
                _employeeBuilder.MonthEnd = value;
            }
        }

        private string _selectedYearEnd = string.Empty;
        public string SelectedYearEnd
        {
            get => _selectedYearEnd;
            set
            {
                if (!SetProperty(value, ref _selectedYearEnd, nameof(SelectedYearEnd))) return;
                _employeeBuilder.YearEnd = value;
            }
        }

        private string _pensionRateEe = string.Empty;
        public string PensionRateEe
        {
            get => _pensionRateEe;
            set
            {
                if (!SetProperty(value, ref _pensionRateEe, nameof(PensionRateEe))) return;
                if (InputValidation.ValidateAsPercentage(value, out double result))
                {
                    _employeeBuilder.PensionRateEe = result;
                    PensionRateEeError = string.Empty;
                }
                else
                {
                    _employeeBuilder.PensionRateEe = null;
                    PensionRateEeError = "Please enter a % amount (0-100)"; 
                }
            }
        }

        private string _pensionRateEr = string.Empty;
        public string PensionRateEr
        {
            get => _pensionRateEr;
            set
            {
                if (!SetProperty(value, ref _pensionRateEr, nameof(PensionRateEr))) return;
                if (InputValidation.ValidateAsPercentage(value, out double result))
                {
                    _employeeBuilder.PensionRateEr = result;
                    PensionRateErError = string.Empty;
                }
                else
                {
                    _employeeBuilder.PensionRateEr = null;
                    PensionRateErError = "Please enter a % amount (0-100)"; 
                }
            }
        }

        private bool _hasStudentLoan;
        public bool HasStudentLoan
        {
            get => _hasStudentLoan;
            set
            { 
                if (!SetProperty(value, ref _hasStudentLoan, nameof(HasStudentLoan))) return;
                _employeeBuilder.HasStudentLoan = value;
            }
        }
        #endregion inputs

        #region error messages
        private string _nameError = string.Empty;
        public string NameError
        {
            get => _nameError;
            set => SetProperty(value, ref _nameError, nameof(NameError));
        }

        private string _idError = string.Empty;
        public string IdError
        {
            get => _idError;
            set => SetProperty(value, ref _idError, nameof(IdError));
        }

        private string _salaryError = string.Empty;
        public string SalaryError
        {
            get => _salaryError;
            set => SetProperty(value, ref _salaryError, nameof(SalaryError));
        }

        private string _pensionRateEeError = string.Empty;
        public string PensionRateEeError
        {
            get => _pensionRateEeError;
            set => SetProperty(value, ref _pensionRateEeError, nameof(PensionRateEeError));
        }

        private string _pensionRateErError = string.Empty;
        public string PensionRateErError
        {
            get => _pensionRateErError;
            set => SetProperty(value, ref _pensionRateErError, nameof(PensionRateErError));
        }

        private string _endDateError = string.Empty;
        public string EndDateError
        {
            get => _endDateError;
            set => SetProperty(value, ref _endDateError, nameof(EndDateError));
        }
        #endregion error messages

        public CreateEmployeeVm(ICprOrganisation organisation,
                                IServiceProvider provider)
            : base(provider)
        {
            _organisation = organisation;
            OrganisationName = organisation.Name;
            OkCommand = new CprCommand(CreateEmployee, _=> ValidDetails);

            _employeeBuilder.CanBuildChanged += OnCanBuildChanged;
        }

        private void OnCanBuildChanged()
        {
            ValidDetails = _employeeBuilder.CanBuild;
        }

        private void CreateEmployee()
        {
            var employee = _employeeBuilder.Build(_organisation);
            if (employee is null)
            {
                throw new ArgumentNullException(nameof(employee)); //TODO: error handling
            }
            _organisation.AddEmployee(employee);
            _employeeBuilder.CanBuildChanged -= OnCanBuildChanged;

            BackCommand.Execute(null);
        }
    }
}