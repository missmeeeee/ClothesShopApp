using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class DiscountCoupon
{
    public int DiscountCouponId { get; set; }

    public string Code { get; set; } = null!;

    public int? CategoryId { get; set; }

    public int Discount { get; set; }

    public decimal MinOrderAmount { get; set; }

    public bool IsActive { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public virtual Category? Category { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
