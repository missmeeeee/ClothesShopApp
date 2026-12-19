using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class Buyer
{
    public int BuyerId { get; set; }

    public string UserLogin { get; set; } = null!;

    public string Name { get; set; } = null!;

    public virtual ICollection<BasketsClothe> BasketsClothes { get; set; } = new List<BasketsClothe>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual User UserLoginNavigation { get; set; } = null!;

    public virtual ICollection<WishlistClothe> WishlistClothes { get; set; } = new List<WishlistClothe>();
}
