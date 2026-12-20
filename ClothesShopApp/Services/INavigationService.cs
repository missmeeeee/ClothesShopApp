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

        void NavigateTo<TViewModel>() where TViewModel : BaseViewModel;
        void GoBack(); // Возврат на предыдущюю страницу
    }
}
