using CPR.Model.Data;
using CPR.Model.Domain;
using CPR.ViewModel.Commands;
using CPR.ViewModel.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;

namespace CPR.ViewModel.VMs
{
    public class CreateOrLoadOrgVm : ViewModelBase
    {
        public ICprCommand CreateOrgCommand { get; }// = new CprCommand(() => navCreateOrg.Navigate()); //TODO: dep-inject
        public ICprCommand LoadOrgCommand { get; }// = new CprCommand(() => navLoadOrg.Navigate());
        public ObservableCollection<ICprOrganisation> Organisations { get; }

        private ICprOrganisation? _selectedOrg;
        public ICprOrganisation? SelectedOrg
        {
            get => _selectedOrg;
            set
            {
                if (SetProperty(value, ref _selectedOrg, nameof(SelectedOrg)))
                {
                    CanLoadOrg = value is not null;
                }
            }
        }

        private bool _canLoadOrg;
        public bool CanLoadOrg
        {
            get => _canLoadOrg;
            set
            {
                if (SetProperty(value, ref _canLoadOrg, nameof(CanLoadOrg)))
                {
                    LoadOrgCommand.UpdateCanExecute();
                }
            }
        }

        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { SetProperty(value, ref _errorMessage, nameof(ErrorMessage)); }
        }

        private string _newOrgName = string.Empty;
        public string NewOrgName
        {
            get => _newOrgName;
            set
            {
                SetProperty(value, ref _newOrgName, nameof(NewOrgName));
                UpdateCanCreateOrg();
            }
        }

        private bool _canCreateOrg;
        public bool CanCreateOrg
        {
            get => _canCreateOrg;
            set
            {
                if (SetProperty(value, ref _canCreateOrg, nameof(CanCreateOrg)))
                {
                    CreateOrgCommand.UpdateCanExecute();
                }
                UpdateErrorMessage();
            }
        }

        private readonly CprSetOrganisationService _setOrgService;

        private readonly CprOrgDataService _dataService;

        public CreateOrLoadOrgVm(CprOrgDataService dataService,
                                 CprSetOrganisationService setOrgService,
                                 IServiceProvider provider)
            : base(provider)
        {
            _dataService     = dataService;
            _setOrgService   = setOrgService;
            LoadOrgCommand   = new CprCommand(() => setOrgService.LogIn(SelectedOrg!), _ => CanLoadOrg);//
            CreateOrgCommand = new CprCommand(CreateOrg, _ => CanCreateOrg);                            // TODO: Factory/dep-inject
            Organisations    = new(dataService.GetAllOrgs());                                           //

            if (!Organisations.Any())
            {
                dataService.CreateDemoData();
                Organisations = new(dataService.GetAllOrgs());
            }
        }

        private void UpdateCanCreateOrg()
        {
            CanCreateOrg = OrgNameMinimumLength() && OrgNameUnique();
        }

        private bool OrgNameMinimumLength()
        {
            return NewOrgName.Length >= CPR_VM.OrgNameMinimumLength;
        }

        private bool OrgNameUnique()
        {
            return !_dataService.OrganisationExists(NewOrgName);
        }

        private void UpdateErrorMessage()
        {
            if (CanCreateOrg || string.IsNullOrEmpty(NewOrgName))
            {
                ErrorMessage = string.Empty;
            }
            else if (!OrgNameMinimumLength())
            {
                ErrorMessage = $"Organisation name must be {CPR_VM.OrgNameMinimumLength} characters or more";
                return;
            }
            else if (!OrgNameUnique())
            {
                ErrorMessage = $"Organisation name must be unique"; //TODO: these messages should be in a config layer(?)
                return;
            }
        }

        private void CreateOrg()
        {
            var config = new CprOrganisationConfig(NewOrgName, null);
            var org = new CprOrganisation(config); //TODO: factory or similar
            _dataService.WriteOrg(org);
            _setOrgService.LogIn(org);
        }
    }
}
