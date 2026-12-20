using Interfaces.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClothesShopApp.ViewModels
{
    public class BasketItemViewModel : BaseViewModel
    {
        #region Информация о товаре
        public int BasketId { get; set; }
        public int ClothesId { get; set; }
        public int ClothesParamsId { get; set; }
        public int CategoryId { get; set; }
        public int? ParentCategoryId { get; set; }
        public string Name { get; set; } = "";
        public string? Brand { get; set; }
        public string CategoryName { get; set; } = "";
        public string Color { get; set; } = "";
        public string Size { get; set; } = "";
        public string? ImagePath { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        #endregion

        #region Количество товара
        private int _quantity;
        public int Quantity
        {
            get => _quantity; 
            set
            {
                if (value < 1 || _quantity == value) return;

                _quantity = value;

                // Изменяем значения общей стоимости в заказе
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalPrice));
                OnPropertyChanged(nameof(CanIncrease));
                OnPropertyChanged(nameof(CanDecrease));
            }
        }

        public bool CanIncrease => Quantity < StockQuantity;
        public bool CanDecrease => Quantity > 1;
        public bool IsAvailable => StockQuantity > 0;
        #endregion

        #region Товар выбран
        private bool _isSelected = true;
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected == value) return;

                _isSelected = value;
                OnPropertyChanged();
            }
        }
        #endregion

        #region Стоимость

        public decimal TotalPrice => Price * Quantity;

        #endregion

        public BasketItemViewModel(BasketItemDTO dto)
        {
            BasketId = dto.BasketId;
            ClothesId = dto.ClothesId;
            ClothesParamsId = dto.ClothesParamsId;
            CategoryId = dto.CategoryId;
            ParentCategoryId = dto.ParentCategoryId;
            Name = dto.Name;
            Brand = dto.Brand;
            CategoryName = dto.CategoryName;
            Color = dto.Color;
            Size = dto.Size;
            ImagePath = dto.ImagePath;
            Price = dto.Price;
            StockQuantity = dto.StockQuantity;
            _quantity = dto.Quantity;
        }
    }
}
