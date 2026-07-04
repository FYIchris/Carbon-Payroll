using CPR.Model;
using CPR.Model.Data;
using CPR.Model.Domain;
using CPR.ViewModel.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;

namespace CPR.ViewModel
{
    public class MainVm : ObservableObject, INotifyPropertyChanged
    {
        public bool Started { get; private set; } = false;

        private readonly NavigationManager _navigationManager;

        private ICprOrganisation? _currentOrg;
        public ICprOrganisation? CurrentOrganisation
        {
            get => _currentOrg;
            set
            {
                SetProperty(value, ref _currentOrg, nameof(CurrentOrganisation));
            }
        }

        private ICprViewModel _currentScreen;
        public ICprViewModel CurrentScreen
        {
            get => _currentScreen;
            private set
            {
                if (SetProperty(value, ref _currentScreen, nameof(CurrentScreen)))
                {
                    CurrentScreen.CanNavigateForward = _navigationManager.CanNavigateForward;
                    CurrentScreen.CanNavigateBack = _navigationManager.CanNavigateBack;
                }
            }
        }

        private readonly ICprData _data;

        public MainVm(ICprData data, NavigationManager navManager)
        {
            _data = data;
            _navigationManager = navManager;
            _currentScreen = _navigationManager.CurrentVm;

            //Subscribe to navigation event (persists for application lifetime so no need to unsubscribe)
            _navigationManager.NavigationChanged += MainVm_NavigationChanged;
        }

        //TODO: Remove all navigation functions from here. Should be sole responsibility for navigation manager.
        public void NavigateTo(ICprViewModel viewModel)
        {
            _navigationManager.NavigateTo(viewModel);
        }

        public void ClearNavigationHistory()
        {
            _navigationManager.ClearHistory();
        }

        public void Start(ICprViewModel startupVm)
        {
            if (Started)
            {
                Debug.WriteLine("Error: Startup may only be run once");
                return;
            }

            if (startupVm is MainVm)
            {
                Debug.WriteLine("Error: Main cannot be startup");
                return;
            }

            _navigationManager.NavigateTo(startupVm, true);
            //Other startup routines go here

            Started = true;
        }

        private void MainVm_NavigationChanged()
        {
            CurrentScreen = _navigationManager.CurrentVm;
        }
    }
}
