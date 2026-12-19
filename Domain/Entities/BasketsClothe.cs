using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class BasketsClothe
{
    public int BasketId { get; set; }

    public int BuyerId { get; set; }

    public int ClothesParamsId { get; set; }

    public int Quantity { get; set; }

    public DateTime AddedAt { get; set; }

    public virtual Buyer Buyer { get; set; } = null!;

    public virtual ClothesParam ClothesParams { get; set; } = null!;

}
