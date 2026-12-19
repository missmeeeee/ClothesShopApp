using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class WishlistClothe
{
    public int WishlistClothesId { get; set; }

    public int ClothesId { get; set; }

    public int BuyerId { get; set; }

    public int Quantity { get; set; }

    public string SelectedSize { get; set; } = null!;

    public string SelectedColor { get; set; } = null!;

    public virtual Buyer Buyer { get; set; } = null!;

    public virtual Clothe Clothes { get; set; } = null!;
}
