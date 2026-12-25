using ClothesShopApp.Commands;
using ClothesShopApp.Services;
using Interfaces.DTO;
using Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace ClothesShopApp.ViewModels
{
    public class LoginViewModel : BaseViewModel, INavigationAware
    {
        #region Зависимости

        private readonly IServiceScopeFactory _scopeFactory;

        private readonly ICurrentUserService _currentUserService;

        private readonly INavigationService _navigationService;

        #endregion

        #region Поля 

        private string _login = "";

        private string _errorMessage = "";

        private bool _isBusy;

        private int _pageVersion;

        #endregion

        #region Свойства

        public string Login
        {
            get => _login;

            set
            {
                if (_login == value) { return; }

                _login = value;

                OnPropertyChanged();

                ErrorMessage = "";
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;

            set
            {
                if (_errorMessage == value) { return; }

                _errorMessage = value;

                OnPropertyChanged();
                OnPropertyChanged(nameof(HasError));
            }
        }

        // Управление видимостью ошибки
        public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

        public bool IsBusy
        {
            get => _isBusy;

            private set
            {
                if (_isBusy == value) { return; }

                _isBusy = value;

                OnPropertyChanged();
                OnPropertyChanged(nameof(IsNotBusy));

                CommandManager.InvalidateRequerySuggested();
            }
        }

        // Блокировка полей при авторизации
        public bool IsNotBusy => !IsBusy;
        #endregion

        #region Команды

        public AsyncRelayCommand LoginCommand { get; }
        public ICommand BackCommand { get; }
        public ICommand OpenRegistrationCommand { get; }

        #endregion


        public LoginViewModel(IServiceScopeFactory scopeFactory, ICurrentUserService currentUserService, INavigationService navigationService)
        {
            _scopeFactory = scopeFactory;
            _currentUserService = currentUserService;
            _navigationService = navigationService;

            LoginCommand = new AsyncRelayCommand(
                async parameter =>
                {
                    if (parameter is string password) { await LoginAsync(password); }
                },
                _ => !IsBusy);

            BackCommand = new AsyncRelayCommand(
                _ => _navigationService.GoBackAsync(),
                _ => !IsBusy && _navigationService.CanGoBack);

            OpenRegistrationCommand = new AsyncRelayCommand(
                _ => _navigationService.NavigateToAsync<RegistrationViewModel>(),
                _ => !IsBusy);
        }

        private async Task LoginAsync(string password)
        {
            if (IsBusy) return;

            int pageVersion = _pageVersion;

            try
            {
                IsBusy = true;

                ErrorMessage = "";

                var loginDTO = new LoginDTO
                {
                    Login = Login,
                    Password = password
                };

                UserDTO user;

                await using (var scope = _scopeFactory.CreateAsyncScope())
                {
                    var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();

                    user = await authService.LoginAsync(loginDTO);
                }

                // Проверка актуальности страницы
                if (pageVersion != _pageVersion)
                    return;

                // Сохранение текущего пользователя
                _currentUserService.SignIn(user);

                // Переход на главную страницу
                await _navigationService.NavigateToAsync<HomeViewModel>();
            }
            catch (ArgumentException ex)
            {
                ErrorMessage = ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    ex.GetType().Name);

                ErrorMessage = "Произошла ошибка при входе";
            }
            finally
            {
                IsBusy = false;
            }
        }

        #region Навигация

        public Task OnNavigatedToAsync()
        {
            ErrorMessage = "";

            return Task.CompletedTask;
        }

        public void OnNavigatedFrom()
        {
            _pageVersion++;

            Login = "";
            ErrorMessage = "";
        }

        #endregion
    }
}
