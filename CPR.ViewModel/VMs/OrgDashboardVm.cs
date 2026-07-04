using CPR.Model.Data;
using CPR.Model.Domain;
using CPR.ViewModel.Commands;
using CPR.ViewModel.Data.Services;
using CPR.ViewModel.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Input;

namespace CPR.ViewModel.VMs
{
    public class OrgDashboardVm : ViewModelBase
    {
        public string OrganisationName { get; }

        public ICommand ManageEmployeesCommand { get; }
        public ICprCommand ManagePayrollCommand { get; }
		public ICprCommand LogOutCommand { get; }

		public OrgDashboardVm(ICprOrganisation org,
                              IServiceProvider serviceProvider,
                              CprNavigationService<ManageEmployeesVm> navManageEmployees,
                              CprNavigationService<ManagePayrollVm> navManagePayroll,
                              CprSetOrganisationService setOrgService)

            : base(serviceProvider)
        {
            OrganisationName = org.Name;

			ManageEmployeesCommand = new CprCommand(() => navManageEmployees.Navigate(org));
			ManagePayrollCommand   = new CprCommand(() => navManagePayroll.Navigate(org));
            LogOutCommand          = new CprCommand(() => setOrgService.LogOut());

            org.EmployeeDataService = serviceProvider.GetRequiredService<CprEmployeeDataService>();
            org.PayrunDataService   = serviceProvider.GetRequiredService<CprPayrunDataService>();
		}
	}
}
