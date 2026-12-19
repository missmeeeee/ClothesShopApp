using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class ClothesParam
{
    public int ClothesParamsId { get; set; }

    public int ClothesId { get; set; }

    public decimal Price { get; set; }

    public string Size { get; set; } = null!;

    public int Quantity { get; set; }

    public string Color { get; set; } = null!;

    public virtual Clothe Clothes { get; set; } = null!;
}
