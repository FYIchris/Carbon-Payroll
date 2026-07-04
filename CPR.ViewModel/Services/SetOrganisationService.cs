using CPR.Model.Domain;
using CPR.ViewModel.VMs;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.ViewModel.Services
{
    public class CprSetOrganisationService(MainVm main,
                                           CprNavigationService<OrgDashboardVm> navDashboard,
                                           CprNavigationService<CreateOrLoadOrgVm> navCreateOrLoad)
    {
        public void LogIn(ICprOrganisation organisation)
        {
            main.CurrentOrganisation = organisation;
            navDashboard.Navigate(organisation);
            main.ClearNavigationHistory();
        }

        public void LogOut()
        {
            main.CurrentOrganisation = null;
            navCreateOrLoad.Navigate();
            main.ClearNavigationHistory();
        }
    }
}
