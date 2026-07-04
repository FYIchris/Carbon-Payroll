using Microsoft.Extensions.DependencyInjection;

namespace CPR.ViewModel.Services
{
    public interface ICprNavigationService
    {
        void Navigate(object? param=null);
    }

    public class CprNavigationService<VM>(IServiceProvider serviceProvider, MainVm mainVm) : ICprNavigationService
        where VM : ICprViewModel
    {
        public void Navigate(object? param=null)
        {
            VM viewModel;

            if (param is null)
            {
                viewModel = ActivatorUtilities.CreateInstance<VM>(serviceProvider);
            }
            else
            {
                viewModel = (VM)ActivatorUtilities.CreateInstance(serviceProvider, typeof(VM), param); //TODO: CA2263
            }

            mainVm.NavigateTo(viewModel);
        }
    }
}
