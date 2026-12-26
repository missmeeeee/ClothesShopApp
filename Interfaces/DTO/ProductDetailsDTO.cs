using System;
using System.Collections.Generic;
using System.Text;

namespace Interfaces.DTO
{
    public class ProductDetailsDTO
    {
        public int ClothesId { get; set; }

        public int CategoryId { get; set; }

        public string Name { get; set; } = "";

        public string? Brand { get; set; }

        public string? Description { get; set; }

        public string? Photo { get; set; }

        public string Gender { get; set; } = "";

        public string CategoryName { get; set; } = "";

        public List<ProductVariantDTO> Variants { get; set; }
            = new();

    }
}
