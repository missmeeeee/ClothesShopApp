using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class OrderItem
{
    public int OrderItemId { get; set; }

    public int OrderId { get; set; }

    public int ClothesParamsId { get; set; }

    public string ProductName { get; set; } = null!;

    public int Quantity { get; set; }

    public decimal PriceAtPurchase { get; set; }

    public string SelectedSize { get; set; } = null!;

    public string SelectedColor { get; set; } = null!;

    public decimal? TotalPrice { get; set; }

    public virtual ClothesParam ClothesParams { get; set; } = null!;

    public virtual Order Order { get; set; } = null!;
}
