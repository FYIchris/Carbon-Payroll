using CPR.ViewModel.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.ViewModel.Commands
{
    public class CprNavigateCommand<T> : CprCommand where T : ICprViewModel
    {
        public CprNavigateCommand(CprNavigationService<T> navService,
                                  Func<object?, bool>? canNavigate=null)
            : base(()=> navService.Navigate(), canNavigate) { }
    }
}
