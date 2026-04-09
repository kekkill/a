using System.Net.Http;
using System.Windows;
using Client.Resources;
using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Services;
using InnovateTaskManagerApp.Application.Session;
using InnovateTaskManagerApp.UI.ViewModels;
using InnovateTaskManagerApp.UI.Views;
using Microsoft.Extensions.Configuration;
using Prism.DryIoc;
using Prism.Ioc;

namespace InnovateTaskManagerApp
{
    public partial class App : PrismApplication
    {
        private readonly IConfiguration _configuration;

        public App()
        {
            _configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .Build();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            ShutdownMode = ShutdownMode.OnLastWindowClose;
            LocalizationManager.ApplyStartupCulture();
            base.OnStartup(e);
        }

        protected override Window CreateShell()
        {
            return Container.Resolve<LanguageSelectionWindow>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterSingleton<AuthSession>();
            containerRegistry.RegisterSingleton<HttpClient>(CreateHttpClient);
            containerRegistry.RegisterSingleton<IWindowService, WindowService>();
            containerRegistry.RegisterSingleton<ITaskAssignmentPolicy, TaskAssignmentPolicy>();

            containerRegistry.Register<IAuthClient, AuthClient>();
            containerRegistry.Register<ITasksClient, TasksClient>();
            containerRegistry.Register<IPrioritiesClient, PrioritiesClient>();
            containerRegistry.Register<IProcessesClient, ProcessesClient>();
            containerRegistry.Register<IUsersClient, UsersClient>();

            containerRegistry.Register<ITaskReferenceDataService, TaskReferenceDataService>();
            containerRegistry.Register<ITaskListService, TaskListService>();

            containerRegistry.Register<SystemClient>();

            containerRegistry.Register<LoginViewModel>();
            containerRegistry.Register<RegisterViewModel>();
            containerRegistry.Register<TasksViewModel>();
            containerRegistry.Register<ProcessesViewModel>();
            containerRegistry.Register<PrioritiesViewModel>();
            containerRegistry.Register<DebugViewModel>();

            containerRegistry.Register<LanguageSelectionWindow>();
            containerRegistry.Register<LoginWindow>();
            containerRegistry.Register<RegisterWindow>();
            containerRegistry.Register<MainWindow>();
        }

        private HttpClient CreateHttpClient()
        {
            string baseUrl = _configuration["Api:BaseUrl"]
                ?? throw new InvalidOperationException("Api:BaseUrl is not configured.");

            return new HttpClient
            {
                BaseAddress = new Uri(baseUrl, UriKind.Absolute)
            };
        }
    }
}