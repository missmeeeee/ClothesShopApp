using BLL.Services;
using BLL.Utility;
using ClothesShopApp.Services;
using ClothesShopApp.ViewModels;
using Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace ClothesShopApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private ServiceProvider? _serviceProvider;
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                var services = new ServiceCollection();

                ConfigureServices(services);

                _serviceProvider = services.BuildServiceProvider(
                    new ServiceProviderOptions
                    {
                        ValidateScopes = true,
                        ValidateOnBuild = true
                    });

                var mainWindow = _serviceProvider
                    .GetRequiredService<MainWindow>();

                MainWindow = mainWindow;

                mainWindow.Show();

                // Получение сервиса навигации
                var navigationService = _serviceProvider
                    .GetRequiredService<INavigationService>();

                // Открытие начальной страницы
                await navigationService
                    .NavigateToAsync<HomeViewModel>();
             }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка запуска приложения",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                Shutdown();
            }
        }

        private void ConfigureServices(IServiceCollection services)
        {
            var configuration = new ConfigurationBuilder()
               .SetBasePath(AppContext.BaseDirectory)
               .AddJsonFile("appsettings.json")
               .Build();

            string connectionString = configuration
                .GetConnectionString("MSSqlDB")
                ?? throw new InvalidOperationException(
                    "Строка подключения не найдена");

            services.AddDb(connectionString);

            // Services
            services.AddScoped<IBasketService, BasketService>();
            services.AddSingleton<ICurrentUserService, CurrentUserService>();
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<IPasswordService, PasswordService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<ICatalogService, CatalogService>();

            // ViewModels
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<HomeViewModel>();
            services.AddSingleton<CatalogViewModel>();
            services.AddSingleton<BasketViewModel>();
            services.AddSingleton<LoginViewModel>();
            services.AddSingleton<RegistrationViewModel>();
            services.AddSingleton<ProfileViewModel>();

            // Windows
            services.AddSingleton<MainWindow>();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider?.Dispose();

            base.OnExit(e);
        }
    }

}
