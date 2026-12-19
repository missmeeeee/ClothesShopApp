using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class Clothe
{
    public int ClothesId { get; set; }

    public string Name { get; set; } = null!;

    public string Category { get; set; } = null!;

    public string? Photo { get; set; }

    public virtual ICollection<BasketsClothe> BasketsClothes { get; set; } = new List<BasketsClothe>();

    public virtual ICollection<ClothesParam> ClothesParams { get; set; } = new List<ClothesParam>();

    public virtual ICollection<OrderEntity> OrderEntities { get; set; } = new List<OrderEntity>();

    public virtual ICollection<WishlistClothe> WishlistClothes { get; set; } = new List<WishlistClothe>();
}
