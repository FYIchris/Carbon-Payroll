using CPR.Model.Data;
using CPR.ViewModel;
using CPR.ViewModel.Commands;
using CPR.ViewModel.Data.Services;
using CPR.ViewModel.Services;
using CPR.ViewModel.VMs;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Input;

namespace CPR.View
{
    public partial class App : Application
    {

        //Set initial startup screen here
        private static ICprViewModel GetFirstScreen() => ServiceProvider.GetRequiredService<CreateOrLoadOrgVm>();

        public static IServiceProvider ServiceProvider { get; private set; } = null!;

        public App()
        {
            var services = new ServiceCollection();
            ConfigureServices(services);
            ServiceProvider = services.BuildServiceProvider();
        }

        //Configure DI container
        private void ConfigureServices(IServiceCollection services)
        {
            //Register Views
            services.AddSingleton<MainWindow>();

            //Register ViewModels
            services.AddSingleton<MainVm>();
            services.AddSingleton<CreateOrLoadOrgVm>();
            services.AddSingleton<DefaultVm>();

            //Register services etc.
            services.AddSingleton<NavigationManager>();
            services.AddSingleton(typeof(CprNavigationService<>), typeof(CprNavigationService<>));
            services.AddTransient<ICprCommand, CprCommand>();
            services.AddTransient<NavigateForwardBackService>();
            services.AddTransient<CprNavigateBackCommand>();
            services.AddTransient<CprNavigateForwardCommand>();
            services.AddSingleton<ICprLookupService, LookupService>();
            services.AddTransient<CprSetOrganisationService>();
            services.AddTransient<CprOrgDataService>();
            services.AddTransient<CprEmployeeDataService>();
            services.AddTransient<CprPayrunDataService>();            

            //Register Models
            services.AddSingleton<ICprData, CprData>();
            services.AddTransient<CprTableData>();
            //services.AddSingleton<CprDatabase>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            //Resolve dependencies
            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            var mainVm = ServiceProvider.GetRequiredService<MainVm>();
            var firstScreen = GetFirstScreen();

            mainVm.Start(firstScreen);
            mainWindow.DataContext = mainVm;
            mainWindow.Show();
        }
    }
}
