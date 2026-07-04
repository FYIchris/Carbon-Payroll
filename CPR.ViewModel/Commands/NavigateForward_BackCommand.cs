using CPR.ViewModel.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.ViewModel.Commands
{
    public class CprNavigateForwardCommand : CprCommand
    {
        public CprNavigateForwardCommand(NavigateForwardBackService navForward)
            : base(()=> navForward.Navigate(NavigationDirection.Forward))
        { }
    }

    public class CprNavigateBackCommand : CprCommand
    {
        public CprNavigateBackCommand(NavigateForwardBackService navBack)
           : base(() => navBack.Navigate(NavigationDirection.Back))
        { }
    }
}
