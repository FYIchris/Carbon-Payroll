using CPR.Model.Data;
using CPR.Model.Data.Repos;
using CPR.Model.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.ViewModel.Services
{
    public abstract class CprDataService<T>(ICprData data) //where T: CprDatabaseObject or something like that        
    {
        //TODO: Make this/these a concrete type and remove child objects(?)
        protected abstract ICprRepo<T> Repo { get; }

        protected readonly ICprData _data = data;
    }

    public abstract class CprOrgBasedDataService<T> : CprDataService<T>
    {
        //TODO: think of a better name for this

        protected readonly ICprOrganisation _org;

        protected CprOrgBasedDataService(MainVm main, ICprData data) : base(data)
        {
            _org = main.CurrentOrganisation ?? throw new NullReferenceException("No current organisation selected");
        }
    }
}
