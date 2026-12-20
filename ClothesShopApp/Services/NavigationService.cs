using ClothesShopApp.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace ClothesShopApp.Services
{
    public class NavigationService : INavigationService
    {
        private readonly IServiceProvider _serviceProvider; // Получение реализаций DI
        private readonly Stack<BaseViewModel> _history = new();
        public BaseViewModel? CurrentView { get; private set; }
        public bool CanGoBack => _history.Count > 0;
        public event Action? CurrentViewChanged;
        public NavigationService(IServiceProvider serviceProvider) { _serviceProvider = serviceProvider; }

        public void NavigateTo<TViewModel>() where TViewModel : BaseViewModel
        {
            var viewModel = _serviceProvider.GetRequiredService<TViewModel>(); // Получение реализации ViewModel

            if (ReferenceEquals(CurrentView, viewModel)) return; // Если в стеке это одна и та же страница

            if (CurrentView != null) { _history.Push(CurrentView); }
            
            CurrentView = viewModel;
            CurrentViewChanged?.Invoke();
        }

        public void GoBack()
        {
            if (!CanGoBack) return;

            CurrentView = _history.Pop();

            CurrentViewChanged?.Invoke();
        }
    }
}
