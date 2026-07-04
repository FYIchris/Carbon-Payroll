using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.ViewModel.Services
{
	public enum NavigationDirection 
	{
		None = 0,
		Back = 1,
		Forward = 2,
	}

    public class NavigateForwardBackService(NavigationManager navManager) : ICprNavigationService
    {
		private readonly NavigationManager _navManager = navManager;

		public void Navigate(object? param=null)
		{
			if (param is null || param is not NavigationDirection)
			{
				return; //TODO: error message
			}
			var direction = (NavigationDirection)param;

			switch (direction) 
			{
				case NavigationDirection.Forward: NavigateFwdBack(_navManager.Forward, 
																  _navManager.CanNavigateForward); break;

				case NavigationDirection.Back: NavigateFwdBack(_navManager.Back, 
															   _navManager.CanNavigateBack); break;

				default: return; //TODO: error message
			}
		}

		private static void NavigateFwdBack(Action navigate, bool canNavigate) 
		{
			if (canNavigate) navigate();
			else; //error message
		}
	}
}
