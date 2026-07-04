using CPR.Model.Data;
using CPR.Model.Data.Repos;
using CPR.Model.Data.Services;
using CPR.Model.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.ViewModel.Services
{
    public class CprOrgDataService : CprDataService<ICprOrganisation>, ICprOrgDataService
    {
        protected override CprOrganisationRepo Repo { get; }

        private readonly HashSet<string> _orgNames;

        public CprOrgDataService(ICprData data) : base(data)
        {
            Repo = _data.GetOrganisationRepo();
            _orgNames = [.. Repo.GetAll().Select((o) => o.Name)];
        }

        public ICprOrganisation? GetOrganisation(string orgName)
        {
            return Repo.Get(orgName);
        }

        public IReadOnlyCollection<ICprOrganisation> GetAllOrgs()
        {
            return Repo.GetAll();
        }

        public bool OrganisationExists(string name) //TODO: Is this the correct place for this method?
        {
            return _orgNames.Contains(name);
        }

        public void WriteOrg(ICprOrganisation organisation)
        {
            CprOrganisationConfig config = new(organisation.Name, organisation.CurrentPayrollDate);
            _orgNames.Add(organisation.Name);
            _data.Write<CprOrganisation>(config);
        }

        public void CreateDemoData()
        {
            _data.CreateDemoData();
        }
    }
}
