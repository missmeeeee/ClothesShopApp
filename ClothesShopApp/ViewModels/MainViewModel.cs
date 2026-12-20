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
        #endregion

        public MainViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;

            _navigationService.CurrentViewChanged += OnCurrentViewChanged;

            HomeCommand = new RelayCommand(
                _ => _navigationService.NavigateTo<HomeViewModel>());

            CatalogCommand = new RelayCommand(
                _ => _navigationService.NavigateTo<CatalogViewModel>());

            BasketCommand = new AsyncRelayCommand(async _ =>
            {
                _navigationService.NavigateTo<BasketViewModel>();

                if (CurrentView is BasketViewModel basket) { await basket.LoadBasketAsync(); }
                
            });

            BackCommand = new RelayCommand(
                _ => _navigationService.GoBack(),
                _ => _navigationService.CanGoBack);

            _navigationService.NavigateTo<HomeViewModel>();
        }

        private void OnCurrentViewChanged()
        {
            OnPropertyChanged(nameof(CurrentView));

            CommandManager.InvalidateRequerySuggested();
        }
    }
}
