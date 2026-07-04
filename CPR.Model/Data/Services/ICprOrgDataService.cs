using CPR.Model.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.Model.Data.Services
{
    public interface ICprOrgDataService
    {
        IReadOnlyCollection<ICprOrganisation> GetAllOrgs();
        void WriteOrg(ICprOrganisation organisation);
    }
}
