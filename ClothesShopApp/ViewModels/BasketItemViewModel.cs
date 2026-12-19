using System;
using System.Collections.Generic;
using System.Text;

namespace ClothesShopApp.ViewModels
{
    public class BasketItemViewModel : BaseViewModel
    {
        public string Name { get; set; } = "";
        public string Color { get; set; } = "";
        public string Size { get; set; } = "";
        public string? ImagePath { get; set; }
        public decimal Price { get; set; }

        private int _quantity = 1;
        public int Quantity
        {
            get => _quantity; 
            set
            {
                if (value < 1 || _quantity == value) return;

                _quantity = value;

                // Изменяем значения общей стоимости в заказе
                OnPropertyChanged();
                //OnPropertyChanged(nameof(TotalPrice));
            }
        }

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

        // Промокод пользователя       
        private string _promoCode = "";
        public string PromoCode
        {
            get => _promoCode;
            set
            {
                if (_promoCode == value) return;

                _promoCode = value;
                OnPropertyChanged();

                DiscountPercent = 0;
                PromoMessage = "";
            }
        }

        // Процент скидки
        private int _discountPercent;
        public int DiscountPercent
        {
            get => _discountPercent;
            set
            {
                _discountPercent = value;

                OnPropertyChanged();
                OnPropertyChanged(nameof(Discount));
                ///OnPropertyChanged(nameof(TotalPrice));
            }
        }

        // Сообщение о применении купона
        private string _promoMessage = "";
        public string PromoMessage
        {
            get => _promoMessage;
            set
            {
                _promoMessage = value;
                OnPropertyChanged();
            }
        }

        private decimal _discount;
        public decimal Discount
        {
            get => _discount;
            private set
            {
                _discount = value;

                OnPropertyChanged();
                //OnPropertyChanged(nameof(TotalPrice));
            }
        }

        //public decimal Subtotal => Items.Where
        // Сумма скидки
        //public decimal TotalPrice => Subtotal - Discount;
    }
}
