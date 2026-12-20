using BLL.Services;
using ClothesShopApp.Commands;
using Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;

namespace ClothesShopApp.ViewModels
{
    public class BasketViewModel : BaseViewModel
    {
        private readonly IServiceScopeFactory _scopeFactory;

        private readonly ICurrentUserService _currentUserService;
        #region Поля

        private string _promoCode = "";
        private string _promoMessage = "";
        private decimal _discount;
        private string _errorMessage = "";
        private bool _isBusy;

        #endregion

        // Коллекция товаров
        public ObservableCollection<BasketItemViewModel> Items { get; } = new();

        #region Команды

        public ICommand LoadBasketCommand { get; }
        public ICommand IncreaseCommand { get; }
        public ICommand DecreaseCommand { get; }
        public ICommand RemoveSelectedCommand { get; }
        public ICommand ClearBasketCommand { get; }

        #endregion

        #region Состояние интерфейса
        public bool IsBusy
        {
            get => _isBusy;

            private set
            {
                _isBusy = value;

                OnPropertyChanged();
                OnPropertyChanged(nameof(IsNotBusy));
            }
        }
        public bool IsNotBusy => !IsBusy;
        public bool IsEmpty => Items.Count == 0;
        public bool HasItems => Items.Count > 0;
        public bool HasSelectedItems =>
            Items.Any(item => item.IsSelected);

        public string ErrorMessage
        {
            get => _errorMessage;

            private set
            {
                _errorMessage = value;
                OnPropertyChanged();
            }
        }
        #endregion

        #region Количество товаров

        public int TotalQuantity =>
            Items.Sum(item => item.Quantity);

        public int SelectedQuantity =>
            Items.Where(item => item.IsSelected)
                 .Sum(item => item.Quantity);

        #endregion

        #region Выбор всех товаров

        public bool IsAllSelected
        {
            get => Items.Count > 0 &&
                   Items.All(item => item.IsSelected);

            set
            {
                foreach (var item in Items)
                {
                    item.IsSelected = value;
                }

                OnPropertyChanged();
            }
        }

        #endregion

        #region Стоимость заказа

        public decimal Subtotal =>
            Items.Where(item => item.IsSelected)
                 .Sum(item => item.TotalPrice);

        public decimal Discount
        {
            get => _discount;

            private set
            {
                _discount = value;

                OnPropertyChanged();

                OnPropertyChanged(nameof(TotalPrice));
            }
        }

        public decimal TotalPrice => Subtotal - Discount;

        #endregion

        #region Промокод

        public string PromoCode
        {
            get => _promoCode;

            set
            {
                if (_promoCode == value)
                    return;

                _promoCode = value;

                Discount = 0;

                PromoMessage = "";

                OnPropertyChanged();
            }
        }

        public string PromoMessage
        {
            get => _promoMessage;

            private set
            {
                _promoMessage = value;
                OnPropertyChanged();
            }
        }

        #endregion

        #region Функции 

        /// <summary>
        /// Загрузка корзины
        /// </summary>
        public Task LoadBasketAsync()
        {
            return ExecuteAsync(async (basketService, buyerId) =>
            {
                var items = await basketService
                    .GetBasketAsync(buyerId);

                foreach (var item in Items)
                {
                    item.PropertyChanged -= ItemPropertyChanged;
                }

                Items.Clear();

                foreach (var item in items)
                {
                    var basketItem = new BasketItemViewModel(item);

                    basketItem.PropertyChanged += ItemPropertyChanged;

                    Items.Add(basketItem);
                }

                UpdateBasket();
            });
        }

        /// <summary>
        /// Изменение количества товара
        /// </summary>
        private Task ChangeQuantityAsync(
            BasketItemViewModel item,
            int difference)
        {
            return ExecuteAsync(async (basketService, buyerId) =>
            {
                int newQuantity = item.Quantity + difference;

                if (newQuantity < 1)
                    return;

                if (newQuantity > item.StockQuantity)
                    return;

                await basketService.UpdateQuantityAsync(
                    buyerId,
                    item.BasketId,
                    newQuantity);

                item.Quantity = newQuantity;
            });
        }

        /// <summary>
        /// Удаление выбранных товаров
        /// </summary>
        private Task RemoveSelectedAsync()
        {
            return ExecuteAsync(async (basketService, buyerId) =>
            {
                var selectedItems = Items
                    .Where(item => item.IsSelected)
                    .ToList();

                try
                {
                    foreach (var item in selectedItems)
                    {
                        await basketService.RemoveAsync(
                            buyerId,
                            item.BasketId);

                        item.PropertyChanged -= ItemPropertyChanged;

                        Items.Remove(item);
                    }
                }
                finally
                {
                    UpdateBasket();
                }
            });
        }

        /// <summary>
        /// Очистка корзины
        /// </summary>
        private Task ClearBasketAsync()
        {
            return ExecuteAsync(async (basketService, buyerId) =>
            {
                await basketService.ClearBasketAsync(buyerId);

                foreach (var item in Items)
                {
                    item.PropertyChanged -= ItemPropertyChanged;
                }

                Items.Clear();

                UpdateBasket();
            });
        }

        /// <summary>
        /// Обновление корзины
        /// </summary>
        private void ItemPropertyChanged(
           object? sender,
           PropertyChangedEventArgs e)
        {
            if (e.PropertyName ==
                    nameof(BasketItemViewModel.Quantity)
                ||
                e.PropertyName ==
                    nameof(BasketItemViewModel.IsSelected))
            {
                UpdateBasket();
            }
        }

        private void UpdateBasket()
        {
            Discount = 0;

            PromoMessage = "";

            OnPropertyChanged(nameof(TotalQuantity));

            OnPropertyChanged(nameof(SelectedQuantity));

            OnPropertyChanged(nameof(Subtotal));

            OnPropertyChanged(nameof(TotalPrice));

            OnPropertyChanged(nameof(IsAllSelected));

            OnPropertyChanged(nameof(IsEmpty));

            OnPropertyChanged(nameof(HasItems));

            OnPropertyChanged(nameof(HasSelectedItems));
        }

        /// <summary>
        /// Обработка операций
        /// </summary>
        private async Task ExecuteAsync(Func<IBasketService, int, Task> action)
        {
            if (_isBusy) return;

            if (_currentUserService.BuyerId is not int buyerId)
            {
                ErrorMessage = "Необходимо авторизоваться";
                return;
            }

            try
            {
                IsBusy = true;
                ErrorMessage = "";

                await using var scope =
                    _scopeFactory.CreateAsyncScope();

                var basketService = scope.ServiceProvider
                    .GetRequiredService<IBasketService>();

                await action(basketService, buyerId);
            }
            catch (InvalidOperationException ex)
            {
                ErrorMessage = ex.Message;
            }
            catch (Exception)
            {
                ErrorMessage = "Ошибка при выполнении операции";
            }
            finally
            {
                IsBusy = false;
            }
        }

        #endregion
        public BasketViewModel(
            IServiceScopeFactory scopeFactory,
            ICurrentUserService currentUserService)
        {
            _scopeFactory = scopeFactory;
            _currentUserService = currentUserService;

            LoadBasketCommand = new RelayCommand(
                async _ => await LoadBasketAsync(),
                _ => !IsBusy);

            IncreaseCommand = new RelayCommand(
                async parameter =>
                {
                    if (parameter is BasketItemViewModel item)
                    {
                        await ChangeQuantityAsync(item, 1);
                    }
                },
                _ => !IsBusy);

            DecreaseCommand = new RelayCommand(
                async parameter =>
                {
                    if (parameter is BasketItemViewModel item)
                    {
                        await ChangeQuantityAsync(item, -1);
                    }
                },
                _ => !IsBusy);

            RemoveSelectedCommand = new RelayCommand(
                async _ => await RemoveSelectedAsync(),
                _ => !IsBusy && HasSelectedItems);

            ClearBasketCommand = new RelayCommand(
                async _ => await ClearBasketAsync(),
                _ => !IsBusy && HasItems);
        }
    }
}