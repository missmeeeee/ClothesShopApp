using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class User
{
    public int UserId { get; set; }

    public string Login { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Administrator? Administrator { get; set; }

    public virtual Buyer? Buyer { get; set; }

    public virtual Worker? Worker { get; set; }
}
