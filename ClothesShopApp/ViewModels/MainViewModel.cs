using ClothesShopApp.Commands;
using ClothesShopApp.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace ClothesShopApp.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly INavigationService _navigationService;
        public BaseViewModel? CurrentView => _navigationService.CurrentView;

        #region Комманды

        public ICommand HomeCommand { get; }
        public ICommand CatalogCommand { get; }
        public ICommand BasketCommand { get; }
        public ICommand BackCommand { get; }
        public ICommand OpenLoginCommand { get; }
        #endregion

        public MainViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;

            _navigationService.CurrentViewChanged += OnCurrentViewChanged;

            HomeCommand = new AsyncRelayCommand(
                _ => _navigationService.NavigateToAsync<HomeViewModel>());

            CatalogCommand = new AsyncRelayCommand(
                _ => _navigationService.NavigateToAsync<CatalogViewModel>());

            BasketCommand = new AsyncRelayCommand(
                _ => _navigationService.NavigateToAsync<BasketViewModel>());

            BackCommand = new AsyncRelayCommand(
                _ => _navigationService.GoBackAsync(),
                _ => _navigationService.CanGoBack);

            OpenLoginCommand = new AsyncRelayCommand(
                _ => _navigationService.NavigateToAsync<LoginViewModel>());
        }

        private void OnCurrentViewChanged()
        {
            OnPropertyChanged(nameof(CurrentView));

            CommandManager.InvalidateRequerySuggested();
        }
    }
}
