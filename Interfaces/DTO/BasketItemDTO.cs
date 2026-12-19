using System;
using System.Collections.Generic;
using System.Text;

namespace Interfaces.DTO
{
    public class BasketItemDTO
    {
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
        public int Quantity { get; set; } // Количество, которое покупатель добавил в корзину
        public int StockQuantity { get; set; } // Товаров на складе
        public decimal TotalPrice => Price * Quantity;

    }
}
