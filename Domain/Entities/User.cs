using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class User
{
    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual Administrator? Administrator { get; set; }

    public virtual Buyer? Buyer { get; set; }

    public virtual Worker? Worker { get; set; }
}
