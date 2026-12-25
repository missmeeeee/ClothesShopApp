using ClothesShopApp.Commands;
using ClothesShopApp.Services;
using Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace ClothesShopApp.ViewModels
{
    public class BasketViewModel : BaseViewModel, INavigationAware
    {
        private readonly IServiceScopeFactory _scopeFactory;

        private readonly ICurrentUserService _currentUserService;
        #region Поля

        private string _promoCode = "";
        private string _promoMessage = "";
        private decimal _discount;
        private string _errorMessage = "";
        private bool _isBusy;
        private bool _updatingSelection;
        private int _session;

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
                if (_isBusy == value) return;
                _isBusy = value;

                OnPropertyChanged();
                OnPropertyChanged(nameof(IsNotBusy));
                CommandManager.InvalidateRequerySuggested();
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
                if (_errorMessage == value) return;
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
                _updatingSelection = true;
                try
                {
                    foreach (var item in Items)
                        item.IsSelected = value;
                }
                finally
                {
                    _updatingSelection = false;
                    UpdateBasket();
                }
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
                if (_discount == value) return;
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
                if (_promoMessage == value) return;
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
            return ExecuteAsync(async (basketService, buyerId, session) =>
            {
                var items = await basketService
                    .GetBasketAsync(buyerId);

                if (session != _session) return;
                ClearItems();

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
            return ExecuteAsync(async (basketService, buyerId, session) =>
            {
                if (!Items.Contains(item)) return;
                if (item.StockQuantity <= 0)
                {
                    ErrorMessage = "Товар закончился";
                    return;
                }

                int newQuantity = item.Quantity + difference;
                if (difference < 0)
                    newQuantity = Math.Min(newQuantity, item.StockQuantity);

                if (newQuantity < 1)
                    return;

                if (newQuantity > item.StockQuantity)
                    return;

                await basketService.UpdateQuantityAsync(
                    buyerId,
                    item.BasketId,
                    newQuantity);

                if (session == _session) item.Quantity = newQuantity;
            });
        }

        /// <summary>
        /// Удаление выбранных товаров
        /// </summary>
        private Task RemoveSelectedAsync()
        {
            return ExecuteAsync(async (basketService, buyerId, session) =>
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

                        if (session != _session) return;
                        item.PropertyChanged -= ItemPropertyChanged;

                        Items.Remove(item);
                    }
                }
                finally
                {
                    if (session == _session) UpdateBasket();
                }
            });
        }

        /// <summary>
        /// Очистка корзины
        /// </summary>
        private Task ClearBasketAsync()
        {
            return ExecuteAsync(async (basketService, buyerId, session) =>
            {
                await basketService.ClearBasketAsync(buyerId);

                if (session != _session) return;
                ClearItems();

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
            if (_updatingSelection) return;

            if (e.PropertyName ==
                    nameof(BasketItemViewModel.Quantity)
                ||
                e.PropertyName ==
                    nameof(BasketItemViewModel.IsSelected))
            {
                UpdateBasket();
            }
        }

        private void ClearItems()
        {
            foreach (var item in Items)
                item.PropertyChanged -= ItemPropertyChanged;

            Items.Clear();
        }

        private void OnUserChanged(object? sender, EventArgs e)
        {
            _session++;

            ClearItems();

            PromoCode = "";

            ErrorMessage = "";

            UpdateBasket();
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
            CommandManager.InvalidateRequerySuggested();
        }

        /// <summary>
        /// Обработка операций
        /// </summary>
        private async Task ExecuteAsync(Func<IBasketService, int, int, Task> action)
        {
            if (IsBusy) return;
            int session = _session;

            if (!_currentUserService.IsAuthenticated)
            {
                ErrorMessage = "Необходимо авторизоваться";
                return;
            }

            if (_currentUserService.BuyerId is not int buyerId)
            {
                ErrorMessage = "Корзина доступна только покупателям";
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

                await action(basketService, buyerId, session);
            }
            catch (InvalidOperationException ex)
            {
                if (session == _session) ErrorMessage = ex.Message;
            }
            catch (Exception)
            {
                if (session == _session) ErrorMessage = "Ошибка при выполнении операции";
            }
            finally
            {
                IsBusy = false;
            }
        }

        #endregion

        #region Навигация 
        /// <summary>
        /// Вызывается при открытии корзины
        /// </summary>
        public Task OnNavigatedToAsync() =>  LoadBasketAsync();

        /// <summary>
        /// Вызывается при уходе из корзины
        /// </summary>
        public void OnNavigatedFrom() => ErrorMessage = "";

        #endregion

        public BasketViewModel(
            IServiceScopeFactory scopeFactory,
            ICurrentUserService currentUserService)
        {
            _scopeFactory = scopeFactory;
            _currentUserService = currentUserService;
            _currentUserService.UserChanged += OnUserChanged;

            LoadBasketCommand = new RelayCommand(
                _ => LoadBasketAsync(),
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
                _ => RemoveSelectedAsync(),
                _ => !IsBusy && HasSelectedItems);

            ClearBasketCommand = new RelayCommand(
                _ => ClearBasketAsync(),
                _ => !IsBusy && HasItems);
        }
    }
}