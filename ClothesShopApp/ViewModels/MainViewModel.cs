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

        private HomeViewModel _homeVM = new();

        #endregion

        #region Комманды

        public ICommand HomeCommand { get; }

        #endregion

        public MainViewModel()
        {
            _currentView = _homeVM;

            HomeCommand = new RelayCommand(_ => CurrentView = _homeVM);
        }
    }
}
