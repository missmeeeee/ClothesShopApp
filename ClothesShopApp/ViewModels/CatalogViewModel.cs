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
    public class CatalogViewModel : BaseViewModel, INavigationAware
    {
        #region Зависимости 

        private readonly IServiceScopeFactory _scopeFactory;

        private readonly INavigationService _navigationService;

        #endregion

        #region Поля

        private readonly Stack<CategoryDTO> _categoryHistory = new();

        private string _selectedGender = "Женский";

        private string _searchText = "";

        private string _errorMessage = "";

        private bool _isBusy;

        private bool _isProductsVisible;

        private bool _isSearchMode;

        private int _pageVersion;

        private bool _returningFromProduct;

        #endregion

        #region Коллекции
        public ObservableCollection<CategoryDTO> Categories
        {
            get;
        } = new();

        public ObservableCollection<ProductDTO> Products
        {
            get;
        } = new();

        #endregion

        #region Категории

        public CategoryDTO? CurrentCategory => _categoryHistory.Count > 0 ? _categoryHistory.Peek() : null;
        public string CategoryTitle => _isSearchMode ? "Результаты поиска" : CurrentCategory?.Name ?? "Каталог";
        public bool CanGoBack => _categoryHistory.Count > 0 || _isSearchMode;

        #endregion

        #region Выбор пола

        public string SelectedGender
        {
            get => _selectedGender;

            private set
            {
                if (_selectedGender == value) return;

                _selectedGender = value;

                OnPropertyChanged();

                OnPropertyChanged(nameof(IsWomenSelected));

                OnPropertyChanged(nameof(IsMenSelected));
            }
        }

        public bool IsWomenSelected => SelectedGender == "Женский";
        public bool IsMenSelected => SelectedGender == "Мужской";

        #endregion

        #region Поиск 

        public string SearchText
        {
            get => _searchText;

            set
            {
                if (_searchText == value) return;

                _searchText = value;

                OnPropertyChanged();

                CommandManager.InvalidateRequerySuggested();
            }
        }

        #endregion

        #region Состояние интерфейса

        public bool IsProductsVisible
        {
            get => _isProductsVisible;

            private set
            {
                if (_isProductsVisible == value)
                    return;

                _isProductsVisible = value;

                OnPropertyChanged();

                OnPropertyChanged(nameof(IsCategoriesVisible));

                OnPropertyChanged(nameof(IsEmpty));
            }
        }

        public bool IsCategoriesVisible => !IsProductsVisible;

        public bool IsBusy
        {
            get => _isBusy;

            private set
            {
                if (_isBusy == value) return;

                _isBusy = value;

                OnPropertyChanged();

                OnPropertyChanged(nameof(IsNotBusy));

                OnPropertyChanged(nameof(IsEmpty));

                CommandManager.InvalidateRequerySuggested();
            }
        }

        public bool IsNotBusy => !IsBusy;

        public string ErrorMessage
        {
            get => _errorMessage;

            private set
            {
                if (_errorMessage == value) return;

                _errorMessage = value;

                OnPropertyChanged();

                OnPropertyChanged(nameof(HasError));

                OnPropertyChanged(nameof(IsEmpty));
            }
        }

        public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

        public bool IsEmpty =>
            !IsBusy &&
            !HasError &&
            (IsProductsVisible
            ? Products.Count == 0
            : Categories.Count == 0);

        public string EmptyMessage =>
            IsProductsVisible
                ? "Товары не найдены"
                : "Категории отсутствуют";

        #endregion

    

        #region Команды

        public ICommand OpenCategoryCommand { get; }
        public ICommand BackCategoryCommand { get; }
        public ICommand SelectGenderCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand OpenProductCommand { get; }

        #endregion

        public CatalogViewModel(IServiceScopeFactory scopeFactory, INavigationService navigationService)
        {
            _scopeFactory = scopeFactory;
            _navigationService = navigationService;

            OpenCategoryCommand = new AsyncRelayCommand(
                async parameter =>
                {
                    if (parameter is CategoryDTO category)
                    {
                        await OpenCategoryAsync(category);
                    }
                },
                _ => !IsBusy);

            BackCategoryCommand = new AsyncRelayCommand(
                _ => GoBackCategoryAsync(),
                _ => !IsBusy && CanGoBack);

            SelectGenderCommand = new AsyncRelayCommand(
                async parameter =>
                {
                    if (parameter is string gender)
                    {
                        await SelectGenderAsync(gender);
                    }
                },
                _ => !IsBusy);

            SearchCommand = new AsyncRelayCommand(
                _ => SearchAsync(),
                _ => !IsBusy && !string.IsNullOrWhiteSpace(SearchText));
            _navigationService = navigationService;

            OpenProductCommand = new AsyncRelayCommand(
                async parameter =>
                {
                    if (parameter is ProductDTO product)
                    {
                        _returningFromProduct = true;

                        await _navigationService.NavigateToAsync<ProductDetailsViewModel>(product.ClothesId);
                    }
                },
                _ => !IsBusy);
        }

        private async Task ExecuteAsync(Func<ICatalogService, int, Task> action)
        {
            if (IsBusy) return;

            int pageVersion = _pageVersion;

            try
            {
                IsBusy = true;

                ErrorMessage = "";

                await using var scope = _scopeFactory.CreateAsyncScope();

                var catalogService = scope.ServiceProvider.GetRequiredService<ICatalogService>();

                await action(catalogService, pageVersion);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    ex.GetType().Name);

                if (pageVersion == _pageVersion)
                {
                    ErrorMessage =
                        "Не удалось загрузить данные каталога";
                }
            }
            finally
            {
                if (pageVersion == _pageVersion)
                {
                    IsBusy = false;
                }
            }
        }

        /// <summary>
        /// Загрузка категорий
        /// </summary>
        private Task LoadCategoryAsync(int? parentCategoryId = null)
        {
            return ExecuteAsync(async (catalogService, pageVersion) =>
            {
                var categories = await catalogService.GetCategoriesAsync(parentCategoryId);

                if (pageVersion != _pageVersion) return;

                Categories.Clear();

                Products.Clear();

                foreach (CategoryDTO dto in categories) { Categories.Add(dto); }

                IsProductsVisible = false;

                UpdateCatalogProperties();
            });
        }

        /// <summary>
        /// Загрузка товаров выбранной категории
        /// </summary>
        private Task LoadProductsAsync(int categoryId)
        {
            return ExecuteAsync(async (catalogService, pageVersion) =>
            {
                var products = await catalogService.GetProductsAsync(categoryId, SelectedGender);

                if (pageVersion != _pageVersion) return;

                ShowProducts(products);
            });
        }

        private void ShowProducts(IEnumerable<ProductDTO> products)
        {
            Categories.Clear();

            Products.Clear();

            foreach (var product in products)
            {
                Products.Add(product);
            }

            IsProductsVisible = true;

            UpdateCatalogProperties();
        }
        
        /// <summary>
        /// Открытие категории
        /// </summary>
        private async Task OpenCategoryAsync(CategoryDTO categoryDTO)
        {
            if (IsBusy) return;

            _categoryHistory.Push(categoryDTO);

            _isSearchMode = false;

            // Если это подкатегория
            if (categoryDTO.HasSubcategories)
            {
                await LoadCategoryAsync(categoryDTO.CategoryId);
            } else
            {
                await LoadProductsAsync(categoryDTO.CategoryId);
            }
        }

        /// <summary>
        /// Возвращение назад
        /// </summary>
        private async Task GoBackCategoryAsync()
        {
            if (IsBusy || !CanGoBack)
                return;

            if (_isSearchMode)
            {
                _isSearchMode = false;

                SearchText = "";
            }
            else
            {
                _categoryHistory.Pop();
            }

            UpdateCatalogProperties();

            await ReloadCurrentLevelAsync();
        }

        private async Task ReloadCurrentLevelAsync()
        {
            if (CurrentCategory == null)
            {
                await LoadCategoryAsync();
            }
            else if (CurrentCategory.HasSubcategories)
            {
                await LoadCategoryAsync(
                    CurrentCategory.CategoryId);
            }
            else
            {
                await LoadProductsAsync(
                    CurrentCategory.CategoryId);
            }
        }

        /// <summary>
        /// Изменение выбранного пола
        /// </summary>
        private async Task SelectGenderAsync(string gender)
        {
            if (IsBusy || SelectedGender == gender)
                return;

            if (gender != "Мужской" && gender != "Женский")
                return;

            SelectedGender = gender;

            if (_isSearchMode)
            {
                await SearchAsync();
            }
            else if (CurrentCategory != null &&
                     !CurrentCategory.HasSubcategories)
            {
                await LoadProductsAsync(
                    CurrentCategory.CategoryId);
            }
        }

        /// <summary>
        /// Поиск товаров
        /// </summary>
        private Task SearchAsync()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
                return Task.CompletedTask;

            return ExecuteAsync(async (catalogService, pageVersion) =>
            {
                var products = await catalogService
                    .SearchProductsAsync(
                        SearchText,
                        SelectedGender);

                if (pageVersion != _pageVersion)
                    return;

                _isSearchMode = true;

                ShowProducts(products);
            });
        }

        #region Навигация

        public async Task OnNavigatedToAsync()
        {
            ErrorMessage = "";

            if (_returningFromProduct)
            {
                _returningFromProduct = false;

                if(_isSearchMode && !string.IsNullOrWhiteSpace(SearchText))
                {
                    await SearchAsync();
                }
                else
                {
                    _isSearchMode = false;

                    await ReloadCurrentLevelAsync();
                }

                return;
            }

            _categoryHistory.Clear();

            _isSearchMode = false;

            SearchText = "";

            Categories.Clear();

            Products.Clear();

            IsProductsVisible = false;

            UpdateCatalogProperties();

            await LoadCategoryAsync();
        }

        public void OnNavigatedFrom()
        {
            _pageVersion++;

            IsBusy = false;

            ErrorMessage = "";
        }

        #endregion

        private void UpdateCatalogProperties()
        {
            OnPropertyChanged(nameof(CurrentCategory));

            OnPropertyChanged(nameof(CategoryTitle));

            OnPropertyChanged(nameof(CanGoBack));

            OnPropertyChanged(nameof(IsEmpty));

            OnPropertyChanged(nameof(EmptyMessage));

            CommandManager.InvalidateRequerySuggested();
        }
    }
}
