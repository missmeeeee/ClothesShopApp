using System;
using System.Collections.Generic;
using System.Text;

namespace Interfaces.DTO
{
    public class ProductDTO
    {
        public int ClothesId { get; set; }

        public int CategoryId { get; set; }

        public string Name { get; set; } = "";

        public string? Brand { get; set; }

        public string? Photo { get; set; }

        public string Gender { get; set; } = "";

        public decimal MinPrice { get; set; }

        public decimal MaxPrice { get; set; }

        public bool IsAvailable { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
