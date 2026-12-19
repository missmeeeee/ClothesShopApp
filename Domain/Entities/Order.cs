using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class Order
{
    public int OrderId { get; set; }

    public int BuyerId { get; set; }

    public DateOnly OrderDate { get; set; }

    public string Status { get; set; } = null!;

    public string ShippingAddres { get; set; } = null!;

    public decimal TotalPrice { get; set; }

    public virtual Buyer Buyer { get; set; } = null!;

    public virtual ICollection<DiscountCoupon> DiscountCoupons { get; set; } = new List<DiscountCoupon>();

    public virtual ICollection<OrderEntity> OrderEntities { get; set; } = new List<OrderEntity>();
}
