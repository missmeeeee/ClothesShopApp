using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class Clothe
{
    public int ClothesId { get; set; }

    public int CategoryId { get; set; }

    public string Name { get; set; } = null!;

    public string? Brand { get; set; }

    public string? Description { get; set; }

    public string Gender { get; set; } = null!;

    public string? Photo { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<ClothesParam> ClothesParams { get; set; } = new List<ClothesParam>();

    public virtual ICollection<WishlistClothe> WishlistClothes { get; set; } = new List<WishlistClothe>();
}
