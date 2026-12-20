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
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection(); // Коллекция регулирующая зависимости

            ConfigureServices(services); // Регистрация зависимостей

            // Контейнер который создает объекты и передает им зависимости
            _serviceProvider = services.BuildServiceProvider(
                new ServiceProviderOptions
                {
                    ValidateScopes = true,
                    ValidateOnBuild = true
                }); 

            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>(); // Создание главного окна

            MainWindow = mainWindow;

            mainWindow.Show();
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

            // ViewModels
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<HomeViewModel>();
            services.AddSingleton<CatalogViewModel>();
            services.AddSingleton<BasketViewModel>();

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
