using ClothesShopApp.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace ClothesShopApp.Services
{
    public class NavigationService : INavigationService
    {
        private readonly IServiceProvider _serviceProvider; // Получение реализаций DI
        private readonly Stack<BaseViewModel> _history = new();
        private bool _isNavigating;
        public BaseViewModel? CurrentView { get; private set; }
        public bool CanGoBack => _history.Count > 0;
        public event Action? CurrentViewChanged;
        public NavigationService(IServiceProvider serviceProvider) { _serviceProvider = serviceProvider; }

        public async Task NavigateToAsync<TViewModel>() where TViewModel : BaseViewModel
        {
            if (_isNavigating)
                return;

            var viewModel = _serviceProvider
                .GetRequiredService<TViewModel>();

            if (ReferenceEquals(CurrentView, viewModel))
                return;

            await ChangeViewAsync(viewModel, true);
        }

        // Возврат на предыдущую страницу
        public async Task GoBackAsync()
        {
            if (!CanGoBack || _isNavigating)
                return;

            var previousView = _history.Peek();

            await ChangeViewAsync(previousView, false);
        }

        private async Task ChangeViewAsync(BaseViewModel viewModel, bool saveHistory)
        {
            try
            {
                _isNavigating = true;

                // Уход с текущей страницы
                if (CurrentView is INavigationAware currentPage)
                {
                    currentPage.OnNavigatedFrom();
                }

                // Обновление текущей страницы
                if (saveHistory)
                {
                    if (CurrentView != null) { _history.Push(CurrentView); }
                }
                else
                {
                    _history.Pop();
                }
                // Установка новой страницы
                CurrentView = viewModel;

                CurrentViewChanged?.Invoke();

                // Загрузка новой страницы
                if (CurrentView is INavigationAware newPage) { await newPage.OnNavigatedToAsync(); }
            } finally
            {
                _isNavigating = false;
            }
        }

        public void ClearHistory()
        {
            _history.Clear();

            CurrentViewChanged?.Invoke();
        }
    }
}
