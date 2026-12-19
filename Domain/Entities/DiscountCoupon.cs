using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class DiscountCoupon
{
    public int DiscountCoupons { get; set; }

    public int OrderId { get; set; }

    public string Category { get; set; } = null!;

    public int Discount { get; set; }

    public virtual Order Order { get; set; } = null!;
}
