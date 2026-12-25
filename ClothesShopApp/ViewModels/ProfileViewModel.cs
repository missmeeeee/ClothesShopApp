using ClothesShopApp.Commands;
using ClothesShopApp.Services;
using Interfaces.DTO;
using Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;

namespace ClothesShopApp.ViewModels
{
    public class ProfileViewModel : BaseViewModel, INavigationAware
    {
        #region Зависимости

        private readonly IServiceScopeFactory _scopeFactory;

        private readonly ICurrentUserService _currentUserService;

        private readonly INavigationService _navigationService;

        #endregion

        #region Поля

        private bool _isBusy;

        private string _errorMessage = "";

        private int _pageVersion;

        #endregion

        #region Информация о пользователе

        public string FullName => $"{_currentUserService.CurrentUser?.Name} " + $"{_currentUserService.CurrentUser?.Surname}";
        public string Login => _currentUserService.CurrentUser?.Login ?? "";
        public string Email => _currentUserService.CurrentUser?.Email ?? "";
        public bool IsBuyer => _currentUserService.IsBuyer;

        #endregion

        #region Свойства

        #region История заказов

        public ObservableCollection<OrderDTO> Orders { get; } = new();
        public bool HasOrders => Orders.Count != 0;
        public bool IsOrdersEmpty => IsBuyer && !IsBusy && !HasOrders && !HasError;

        #endregion

        #region Состояние интерфейса

        public bool IsBusy
        {
            get => _isBusy;

            set
            {
                if (_isBusy == value)
                    return;

                _isBusy = value;

                OnPropertyChanged();

                OnPropertyChanged(nameof(IsNotBusy));
                OnPropertyChanged(nameof(IsOrdersEmpty));

                CommandManager.InvalidateRequerySuggested();
            }
        }

        public bool IsNotBusy => !IsBusy;

        public string ErrorMessage
        {
            get => _errorMessage;

            private set
            {
                if (_errorMessage == value)
                    return;

                _errorMessage = value;

                OnPropertyChanged();

                OnPropertyChanged(nameof(HasError));
                OnPropertyChanged(nameof(IsOrdersEmpty));
            }
        }

        public bool HasError =>
            !string.IsNullOrWhiteSpace(ErrorMessage);

        #endregion

        #endregion

        #region Команды

        public ICommand LogoutCommand { get; }

        #endregion

        public ProfileViewModel(IServiceScopeFactory serviceScopeFactory, ICurrentUserService currentUserService, INavigationService navigationService)
        {
            _scopeFactory = serviceScopeFactory;
            _currentUserService = currentUserService;
            _navigationService = navigationService;

            _currentUserService.UserChanged += OnUserChanged;

            LogoutCommand = new AsyncRelayCommand(
                _ => LogoutAsync(),
                _ => !IsBusy);
        }

        #region Загрузка заказов

        private async Task LoadOrdersAsync()
        {
            if (_currentUserService.BuyerId is not int buyerId) return;

            int pageVersion = _pageVersion;

            try
            {
                IsBusy = true;

                ErrorMessage = "";

                await using var scope = _scopeFactory.CreateAsyncScope();

                var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();

                var orders = await orderService.GetOrderHistoryAsync(buyerId);

                if (pageVersion != _pageVersion) return;

                Orders.Clear();

                foreach (OrderDTO od in orders) { Orders.Add(od); }

                UpdateOrderProperties();
            }
            catch(Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    ex.GetType().Name);

                if (pageVersion == _pageVersion)
                {
                    ErrorMessage =
                        "Не удалось загрузить историю заказов";
                }
            }
            finally
            {
                IsBusy = false;
            }
        }
        private void UpdateOrderProperties()
        {
            OnPropertyChanged(nameof(HasOrders));
            OnPropertyChanged(nameof(IsOrdersEmpty));
        }

        #endregion

        #region Выход из аккаунта

        private async Task LogoutAsync()
        {
            _currentUserService.SignOut();

            await _navigationService.NavigateToAsync<HomeViewModel>();

            _navigationService.ClearHistory();
        }

        #endregion

        #region Изменение пользователя

        private void OnUserChanged(object? sender, EventArgs e)
        {
            _pageVersion++;

            Orders.Clear();

            ErrorMessage = "";

            OnPropertyChanged(nameof(FullName));
            OnPropertyChanged(nameof(Login));
            OnPropertyChanged(nameof(Email));
            OnPropertyChanged(nameof(IsBuyer));

            UpdateOrderProperties();
        }

        #endregion

        #region Навигация

        public async Task OnNavigatedToAsync()
        {
            ErrorMessage = "";

            if (_currentUserService.IsBuyer)
            {
                await LoadOrdersAsync();
            }
        }

        public void OnNavigatedFrom()
        {
            _pageVersion++;

            ErrorMessage = "";
        }

        #endregion
    }
}
