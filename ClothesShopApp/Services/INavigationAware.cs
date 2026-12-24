using System;
using System.Collections.Generic;
using System.Text;

namespace ClothesShopApp.Services
{
    public interface INavigationAware
    {
        // Вызывается при переходе на другую страницу для подгрузки данных
        Task OnNavigatedToAsync(); 
        // Синхронный метод при уходе со страницы
        void OnNavigatedFrom();
    }
}
