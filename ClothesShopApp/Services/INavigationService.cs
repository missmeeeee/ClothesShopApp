using ClothesShopApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClothesShopApp.Services
{
    public interface INavigationService
    {
        BaseViewModel? CurrentView { get; } // Страница которую видит пользователь
        bool CanGoBack { get; } // Есть ли предыдущая страница для возврата

        event Action? CurrentViewChanged; // Событие вызывается при изменении текущей страницы

        Task NavigateToAsync<TViewModel>() where TViewModel : BaseViewModel;
        Task NavigateToAsync<TViewModel>(int id) where TViewModel : BaseViewModel;
        Task GoBackAsync(); // Возврат на предыдущюю страницу

        void ClearHistory();
    }
}
