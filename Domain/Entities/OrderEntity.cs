using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class OrderEntity
{
    public int OrderEntityId { get; set; }

    public int OrderId { get; set; }

    public int ClothesId { get; set; }

    public int Quantity { get; set; }

    public decimal PriceAtPurchase { get; set; }

    public string SelectedSize { get; set; } = null!;

    public string SelectedColor { get; set; } = null!;

    public virtual Clothe Clothes { get; set; } = null!;

    public virtual Order Order { get; set; } = null!;
}
