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
    public class RegistrationViewModel : BaseViewModel, INavigationAware
    {
        #region Зависимости

        private readonly IServiceScopeFactory _scopeFactory;

        private readonly ICurrentUserService _currentUserService;

        private readonly INavigationService _navigationService;

        #endregion

        #region Поля

        private string _login = "";

        private string _name = "";

        private string _surname = "";

        private string _email = "";

        private string _phone = "";

        private string _errorMessage = "";

        private bool _isBusy;

        private int _pageVersion;

        #endregion

        #region Данные пользователя

        public string Login
        {
            get => _login;

            set
            {
                if (_login == value)
                    return;

                _login = value;

                OnPropertyChanged();

                ErrorMessage = "";
            }
        }

        public string Name
        {
            get => _name;

            set
            {
                if (_name == value)
                    return;

                _name = value;

                OnPropertyChanged();

                ErrorMessage = "";
            }
        }

        public string Surname
        {
            get => _surname;

            set
            {
                if (_surname == value)
                    return;

                _surname = value;

                OnPropertyChanged();

                ErrorMessage = "";
            }
        }

        public string Email
        {
            get => _email;

            set
            {
                if (_email == value)
                    return;

                _email = value;

                OnPropertyChanged();

                ErrorMessage = "";
            }
        }

        public string Phone
        {
            get => _phone;

            set
            {
                if (_phone == value)
                    return;

                _phone = value;

                OnPropertyChanged();

                ErrorMessage = "";
            }
        }

        #endregion

        #region Состояние интерфейса

        public string ErrorMessage
        {
            get => _errorMessage;

            private set
            {
                if (_errorMessage == value) { return; }

                _errorMessage = value;

                OnPropertyChanged();

                OnPropertyChanged(nameof(HasError));
            }
        }
        public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

        public bool IsBusy
        {
            get => _isBusy;

            private set
            {
                if (_isBusy == value) return;

                _isBusy = value;

                OnPropertyChanged();

                OnPropertyChanged(nameof(IsNotBusy));

                CommandManager.InvalidateRequerySuggested();
            }
        }

        public bool IsNotBusy => !IsBusy;

        #endregion

        #region Команды

        public AsyncRelayCommand RegisterCommand { get; }
        public ICommand BackCommand { get; }

        #endregion

        public RegistrationViewModel(
            IServiceScopeFactory scopeFactory,
            ICurrentUserService currentUserService,
            INavigationService navigationService)
        {
            _scopeFactory = scopeFactory;
            _currentUserService = currentUserService;
            _navigationService = navigationService;

            RegisterCommand = new AsyncRelayCommand(
                async parameter =>
                {
                    if (parameter is ValueTuple<string, string> passwords)
                    {
                        await RegisterAsync(
                            passwords.Item1,
                            passwords.Item2);
                    }
                },
                _ => !IsBusy);

            BackCommand = new AsyncRelayCommand(
                _ => _navigationService.GoBackAsync(),
                _ => !IsBusy && _navigationService.CanGoBack);
        }

        private async Task RegisterAsync(string password, string confirmPassword)
        {
            if (IsBusy) return;

            int pageVersion = _pageVersion;

            try
            {
                IsBusy = true;

                if (string.IsNullOrWhiteSpace(password))
                {
                    ErrorMessage = "Введите пароль";
                    return;
                }

                if (string.IsNullOrWhiteSpace(confirmPassword))
                {
                    ErrorMessage = "Подтвердите пароль";
                    return;
                }

                if (password != confirmPassword)
                {
                    ErrorMessage = "Пароли не совпадают";
                    return;
                }

                var registrationDTO = new RegistrationDTO
                {
                    Login = Login,

                    Password = password,

                    Name = Name,

                    Surname = string.IsNullOrWhiteSpace(Surname)
                    ? null
                    : Surname.Trim(),

                    Email = string.IsNullOrWhiteSpace(Email)
                    ? null
                    : Email.Trim(),

                    Phone = string.IsNullOrWhiteSpace(Phone)
                    ? null
                    : Phone.Trim()
                };

                UserDTO user;

                await using (var scope = _scopeFactory.CreateAsyncScope())
                {
                    var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();

                    user = await authService.RegisterAsync(registrationDTO);
                }

                // Проверка актуальности страницы
                if (pageVersion != _pageVersion)
                    return;

                // Автоматическая авторизация
                _currentUserService.SignIn(user);

                // Переход на главную страницу
                await _navigationService
                    .NavigateToAsync<HomeViewModel>();
            }
            catch (ArgumentException ex)
            {
                if (pageVersion == _pageVersion) { ErrorMessage = ex.Message; }
            }
            catch (InvalidOperationException ex)
            {
                if (pageVersion == _pageVersion) { ErrorMessage = ex.Message; }              
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    ex.GetType().Name);

                if (pageVersion == _pageVersion)
                {
                    ErrorMessage = "Произошла ошибка при регистрации";
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        public Task OnNavigatedToAsync()
        {
            ErrorMessage = "";

            return Task.CompletedTask;
        }

        public void OnNavigatedFrom()
        {
            _pageVersion++;

            ClearFields();
        }

        private void ClearFields()
        {
            Login = "";

            Name = "";

            Surname = "";

            Email = "";

            Phone = "";

            ErrorMessage = "";
        }
    }
}
