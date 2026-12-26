using System;
using System.Collections.Generic;
using System.Text;

namespace Interfaces.DTO
{
    public class ProductVariantDTO
    {
        public int ClothesParamsId { get; set; }

        public string Size { get; set; } = "";

        public string Color { get; set; } = "";

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public bool IsAvailable => Quantity > 0;

    }
}
