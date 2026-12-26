using ClothesShopApp.Commands;
using ClothesShopApp.Services;
using Interfaces.DTO;
using Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ClothesShopApp.ViewModels
{
    public class ProductDetailsViewModel : BaseViewModel, INavigationAware
    {
        #region Зависимости

        private readonly IServiceScopeFactory _scopeFactory;

        private readonly ICurrentUserService _currentUserService;

        private readonly INavigationService _navigationService;

        private readonly int _clothesId;

        #endregion

        #region Поля

        private ProductDetailsDTO? _product;

        private ProductVariantDTO? _selectedVariant;

        private string? _selectedColor;

        private string? _selectedSize;

        private string _errorMessage = "";

        // Сообщение о добавлении товара
        private string _successMessage = "";

        private bool _isBusy;

        private int _pageVersion;

        #endregion

        #region Информация о товаре

        public ProductDetailsDTO? Product
        {
            get => _product;

            private set
            {
                _product = value;

                OnPropertyChanged();

                OnPropertyChanged(nameof(HasProduct));

                OnPropertyChanged(nameof(IsAvailable));

                OnPropertyChanged(nameof(DisplayPrice));
            }
        }

        public bool HasProduct => Product != null;

        public bool IsAvailable =>
            Product?.Variants.Any(variant =>
                variant.IsAvailable) == true;

        #endregion

        #region Коллекции 

        public ObservableCollection<string> Colors { get; } = new();
        public ObservableCollection<string> Sizes { get; } = new();

        #endregion

        #region Выбранные характеристики

        public string? SelectedColor
        {
            get => _selectedColor;

            set
            {
                if (_selectedColor == value)
                    return;

                _selectedColor = value;

                OnPropertyChanged();

                SelectedSize = null;

                UpdateSizes();

                UpdateSelectedVariant();

                ClearMessages();
            }
        }

        public string? SelectedSize
        {
            get => _selectedSize;

            set
            {
                if (_selectedSize == value)
                    return;

                _selectedSize = value;

                OnPropertyChanged();

                UpdateSelectedVariant();

                ClearMessages();
            }
        }

        public ProductVariantDTO? SelectedVariant
        {
            get => _selectedVariant;

            private set
            {
                _selectedVariant = value;

                OnPropertyChanged();

                OnPropertyChanged(nameof(DisplayPrice));

                OnPropertyChanged(nameof(StockQuantity));

                OnPropertyChanged(nameof(CanAddToBasket));

                OnPropertyChanged(nameof(HasSelectedVariant));

                CommandManager.InvalidateRequerySuggested();
            }
        }

        public bool HasSelectedVariant =>
            SelectedVariant != null;

        #endregion

        #region Стоимость и наличие

        public int StockQuantity => SelectedVariant?.Quantity ?? 0;
        public bool CanAddToBasket => SelectedVariant?.IsAvailable == true && !IsBusy;

        public string DisplayPrice
        {
            get
            {
                if (Product == null) return "";

                if (SelectedVariant != null) return $"{SelectedVariant.Price:N0} ₽";

                var variants = Product.Variants.Where(variant => variant.IsAvailable && (SelectedColor == null || variant.Color == SelectedColor)).ToList();

                if (variants.Count == 0)
                    return "Нет в наличии";

                decimal minPrice =
                    variants.Min(variant => variant.Price);

                decimal maxPrice =
                    variants.Max(variant => variant.Price);

                if (minPrice != maxPrice)
                {
                    return $"от {minPrice:N0} ₽";
                }

                return $"{minPrice:N0} ₽";
            }
        }

        #endregion


        #region Состояние интерфейса

        public bool IsBusy
        {
            get => _isBusy;

            private set
            {
                if (_isBusy == value)
                    return;

                _isBusy = value;

                OnPropertyChanged();

                OnPropertyChanged(nameof(IsNotBusy));

                OnPropertyChanged(nameof(CanAddToBasket));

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
            }
        }

        public bool HasError =>
            !string.IsNullOrWhiteSpace(ErrorMessage);

        public string SuccessMessage
        {
            get => _successMessage;

            private set
            {
                if (_successMessage == value)
                    return;

                _successMessage = value;

                OnPropertyChanged();

                OnPropertyChanged(nameof(HasSuccess));
            }
        }

        public bool HasSuccess =>
            !string.IsNullOrWhiteSpace(SuccessMessage);

        #endregion

        #region Команды

        public ICommand AddToBasketCommand { get; }
        public ICommand BackCommand { get; }

        #endregion

        public ProductDetailsViewModel(IServiceScopeFactory scopeFactory, ICurrentUserService currentUserService, INavigationService navigationService, int clothesId)
        {
            _scopeFactory = scopeFactory;
            _currentUserService = currentUserService;
            _navigationService = navigationService;
            _clothesId= clothesId;

            AddToBasketCommand = new AsyncRelayCommand(
                _ => AddToBasketAsync(),
                _ => CanAddToBasket);

            BackCommand = new AsyncRelayCommand(
                _ => _navigationService.GoBackAsync(),
                _ => !IsBusy && _navigationService.CanGoBack);
        }

        private void ClearMessages()
        {
            ErrorMessage = "";

            SuccessMessage = "";
        }

        private async Task LoadProductAsync()
        {
            if (IsBusy) return;

            int pageVersion = _pageVersion;

            try
            {
                IsBusy = true;

                ClearMessages();

                Product = null;

                Colors.Clear();

                Sizes.Clear();

                SelectedColor = null;

                SelectedSize = null;

                SelectedVariant = null;

                await using var scope = _scopeFactory.CreateAsyncScope();

                var catalogService = scope.ServiceProvider.GetRequiredService<ICatalogService>();

                var product = await catalogService.GetProductDetailsAsync(_clothesId);

                if (pageVersion != _pageVersion) return;

                Product = product;

                LoadColors();
            }
            catch (InvalidOperationException ex)
            {
                if (pageVersion == _pageVersion)
                    ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    ex.GetType().Name);

                if (pageVersion == _pageVersion)
                {
                    ErrorMessage =
                        "Не удалось загрузить информацию о товаре";
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// Загрузка цветов товара
        /// </summary>
        private void LoadColors()
        {
            Colors.Clear();

            if (Product == null) return;

            var colors = Product.Variants
                .Where(variant => variant.IsAvailable)
                .Select(variant => variant.Color)
                .Distinct()
                .OrderBy(color => color)
                .ToList();

            foreach (var color in colors) { Colors.Add(color); }

            SelectedColor = Colors.FirstOrDefault();
        }

        /// <summary>
        /// Обновление размеров выбранного цвета
        /// </summary>
        private void UpdateSizes()
        {
            Sizes.Clear();

            if (Product == null || SelectedColor == null)
                return;

            var sizes = Product.Variants
                .Where(variant =>
                    variant.Color == SelectedColor &&
                    variant.IsAvailable)
                .Select(variant => variant.Size)
                .Distinct()
                .ToList();

            foreach (var size in sizes)
            {
                Sizes.Add(size);
            }
        }

        /// <summary>
        /// Определение выбранной комбинации цвета и размера
        /// </summary>
        private void UpdateSelectedVariant()
        {
            if (Product == null || SelectedColor == null || SelectedSize == null)
            {
                SelectedVariant = null;

                return;
            }

            SelectedVariant = Product.Variants.FirstOrDefault(variant => variant.Color == SelectedColor && variant.Size == SelectedSize && variant.IsAvailable);
        }

        private async Task AddToBasketAsync()
        {
            if (IsBusy) return;

            if (SelectedVariant == null || !SelectedVariant.IsAvailable)
            {
                ErrorMessage = "Выберите цвет и размер";

                return;
            }
            
            if (!_currentUserService.IsAuthenticated)
            {
                await _navigationService.NavigateToAsync<LoginViewModel>();

                return;
            }

            if (_currentUserService.BuyerId is not int buyerId)
            {
                ErrorMessage = "Добавление товара доступно только покупателям";

                return;
            }

            int pageVersion = _pageVersion;

            int clothesParamsId = SelectedVariant.ClothesParamsId;

            try
            {
                IsBusy = true;

                ClearMessages();

                await using var scope = _scopeFactory.CreateAsyncScope();

                var basketService = scope.ServiceProvider.GetRequiredService<IBasketService>();

                await basketService.AddToBasketAsync(buyerId, clothesParamsId);

                if (pageVersion != _pageVersion || buyerId != _currentUserService.BuyerId)
                {
                    return;
                }

                SuccessMessage = "Товар добавлен в корзину";
            }
            catch (InvalidOperationException ex)
            {
                if (pageVersion == _pageVersion)
                    ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    ex.GetType().Name);

                if (pageVersion == _pageVersion)
                {
                    ErrorMessage =
                        "Не удалось добавить товар в корзину";
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        #region Навигация

        public async Task OnNavigatedToAsync()
        {
            await LoadProductAsync();
        }

        public void OnNavigatedFrom()
        {
            _pageVersion++;

            ClearMessages();
        }

        #endregion
    }
}
