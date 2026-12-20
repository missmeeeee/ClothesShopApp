using ClothesShopApp.Commands;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace ClothesShopApp.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private BaseViewModel _currentView;

        public BaseViewModel CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        #region Создание VM 

        private HomeViewModel _homeVM;
        private CatalogViewModel _catalogVM;
        private BasketViewModel _basketVM;

        #endregion

        #region Комманды

        public ICommand HomeCommand { get; }
        public ICommand CatalogCommand { get; }
        public ICommand BasketCommand { get; }

        #endregion

        public MainViewModel(
            HomeViewModel homeViewModel, 
            CatalogViewModel catalogViewModel,
            BasketViewModel basketViewModel)
        {
            _homeVM = homeViewModel;
            _catalogVM = catalogViewModel;
            _basketVM = basketViewModel;

            _currentView = _homeVM;

            HomeCommand = new RelayCommand(_ => CurrentView = _homeVM);
            CatalogCommand = new RelayCommand(_ => CurrentView = _catalogVM);
            BasketCommand = new RelayCommand(async _ => 
            {
                CurrentView = _basketVM;

                await _basketVM.LoadBasketAsync();
            });  
        }
    }
}
