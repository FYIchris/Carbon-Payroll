using CPR.Model;
using CPR.ViewModel.Commands;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace CPR.ViewModel
{
    public interface ICprViewModel : INotifyPropertyChanged
    {
        ICprCommand BackCommand { get; }
        ICprCommand ForwardCommand { get; }
        bool CanNavigateForward { get; set; }
        bool CanNavigateBack { get; set; }
    }

    public abstract class ViewModelBase(IServiceProvider serviceProvider) : ObservableObject, ICprViewModel
    {
        public ICprCommand ForwardCommand { get; } 
            = serviceProvider.GetRequiredService<CprNavigateForwardCommand>(); //TODO: replace with factory method?
        public ICprCommand BackCommand { get; } 
            = serviceProvider.GetRequiredService<CprNavigateBackCommand>();

        private bool _canNavigateForward;
        public bool CanNavigateForward
        {
            get => _canNavigateForward;
            set
            {
                if (SetProperty(value, ref _canNavigateForward, nameof(CanNavigateForward))) 
                {
                    ForwardCommand.UpdateCanExecute();
                }
            }
        }

        private bool _canNavigateBack = true;
        public bool CanNavigateBack
        {
            get => _canNavigateBack;
            set
            {
                if (SetProperty(value, ref _canNavigateBack, nameof(CanNavigateBack)))
                {
                    BackCommand.UpdateCanExecute();
                }
            }
        }
    }
}
