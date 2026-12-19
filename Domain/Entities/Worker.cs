using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class Worker
{
    public int WorkerId { get; set; }

    public int UserId { get; set; }

    public string Name { get; set; } = null!;

    public string? Surname { get; set; }

    public int CountCards { get; set; }

    public virtual User User { get; set; } = null!;
}
