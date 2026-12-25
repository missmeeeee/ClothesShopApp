using ClothesShopApp.Commands;
using ClothesShopApp.Services;
using Interfaces.Services;
using MahApps.Metro.IconPacks;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace ClothesShopApp.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        #region Зависимости

        private readonly INavigationService _navigationService;

        private readonly ICurrentUserService _currentUserService;

        #endregion

        #region Команды

        public ICommand HomeCommand { get; }
        public ICommand CatalogCommand { get; }
        public ICommand BasketCommand { get; }
        public ICommand BackCommand { get; }
        public ICommand ProfileCommand { get; }

        #endregion

        #region Свойства

        public BaseViewModel? CurrentView => _navigationService.CurrentView;
        public bool IsAuthenticated => _currentUserService.IsAuthenticated;
        public string ProfileButtonText => IsAuthenticated ? "Профиль" : "Войти";
        public PackIconMaterialKind ProfileButtonIcon => IsAuthenticated ? PackIconMaterialKind.AccountOutline : PackIconMaterialKind.Login;

        #endregion

        public MainViewModel(INavigationService navigationService, ICurrentUserService currentUserService)
        {
            _navigationService = navigationService;
            _currentUserService = currentUserService;

            _navigationService.CurrentViewChanged += OnCurrentViewChanged;
            _currentUserService.UserChanged += OnUserChanged;

            HomeCommand = new AsyncRelayCommand(
                _ => _navigationService.NavigateToAsync<HomeViewModel>());

            CatalogCommand = new AsyncRelayCommand(
                _ => _navigationService.NavigateToAsync<CatalogViewModel>());

            BasketCommand = new AsyncRelayCommand(
                _ => _navigationService.NavigateToAsync<BasketViewModel>());

            BackCommand = new AsyncRelayCommand(
                _ => _navigationService.GoBackAsync(),
                _ => _navigationService.CanGoBack);

            ProfileCommand = new AsyncRelayCommand(
                _ => OpenProfileAsync());
        }

        #region Методы
        private async Task OpenProfileAsync()
        {
            if (_currentUserService.IsAuthenticated)
            {
                await _navigationService.NavigateToAsync<ProfileViewModel>();
            } else
            {
                await _navigationService.NavigateToAsync<LoginViewModel>();
            }
        }
        private void OnCurrentViewChanged()
        {
            OnPropertyChanged(nameof(CurrentView));

            CommandManager.InvalidateRequerySuggested();
        }
        private void OnUserChanged(object? sender, EventArgs e)
        {
            OnPropertyChanged(nameof(IsAuthenticated));

            OnPropertyChanged(nameof(ProfileButtonText));

            OnPropertyChanged(nameof(ProfileButtonIcon));
        }
        #endregion
    }
}
