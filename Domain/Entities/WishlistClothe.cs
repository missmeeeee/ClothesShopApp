using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class WishlistClothe
{
    public int WishlistId { get; set; }

    public int BuyerId { get; set; }

    public int ClothesId { get; set; }

    public DateTime AddedAt { get; set; }

    public virtual Buyer Buyer { get; set; } = null!;

    public virtual Clothe Clothes { get; set; } = null!;
}
