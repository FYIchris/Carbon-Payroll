using CPR.Model.Domain;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.Model.Data.Repos
{
    public class CprOrganisationRepo : CprRepo, ICprRepo<ICprOrganisation>
    {
        public CprOrganisationRepo(string connectionString) : base(connectionString) { }

        public ICprOrganisation? Get(string name)
        {
            var query = "SELECT * FROM Organisation WHERE id IS @val0 LIMIT 1";
            var values = new List<object>
            {
                name
            };
            return GetOrganisations(query, values).FirstOrDefault();
        }

        public IReadOnlyCollection<ICprOrganisation> GetAll()
        {
            return GetAllOrganisations();
        }

        public IReadOnlyCollection<ICprOrganisation> GetAllWhere(Predicate<ICprOrganisation> predicate)
        {
            var orgs = GetAllOrganisations();
            foreach (var org in orgs)
            {
                if (!predicate(org)) orgs.Remove(org);
            }
            return orgs;
        }

        private List<ICprOrganisation> GetAllOrganisations()
        {
            var orgs = ReadDataRows(_connectionString, "SELECT * FROM Organisation", []);
            return [.. orgs.Select(o => CreateOrg(o))];
        }

        private List<ICprOrganisation> GetOrganisations(string query, List<object> values)
        {
            var orgData = ReadDataRows(_connectionString, query, values);
            return [.. orgData.Select(x => CreateOrg(x))];
        }

        private ICprOrganisation CreateOrg(Dictionary<string, object> data)
        {
            var name = GetString(data["id"]);
            var date = GetNullableDate(data["payroll_date"]);
            return new CprOrganisation(new(name, date));
        }
    }
}
