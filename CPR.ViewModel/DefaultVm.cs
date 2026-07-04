using CPR.Model;
using CPR.ViewModel.Commands;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.ViewModel
{
    public class DefaultVm : ObservableObject, ICprViewModel
    {
        public ICprCommand BackCommand { get; } = new CprCommand(()=> {});
        public ICprCommand ForwardCommand { get; } = new CprCommand(() => {});
        public bool CanNavigateForward { get; set; }
        public bool CanNavigateBack { get; set; }
    }
}
