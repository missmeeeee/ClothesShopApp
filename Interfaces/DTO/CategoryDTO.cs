using System;
using System.Collections.Generic;
using System.Text;

namespace Interfaces.DTO
{
    public class CategoryDTO
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = "";
        public int? ParentCategoryId { get; set; }
        public bool HasSubcategories { get; set; }
    }
}
