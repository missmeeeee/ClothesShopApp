using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace ClothesShopApp.ViewModels
{
    public class CatalogViewModel : BaseViewModel
    {
        public ObservableCollection<string> Categories { get; set; } = new ObservableCollection<string>()
        {
            "Футболки",
            "Кофты",
            "Брюки",
            "Джинсы",
            "Обувь",
            "Спортивная одежда",
        };
    }
}
