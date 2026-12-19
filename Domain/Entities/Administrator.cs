using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class Administrator
{
    public int AdministratorId { get; set; }

    public int UserId { get; set; }

    public string Name { get; set; } = null!;

    public string? Surname { get; set; }

    public virtual User User { get; set; } = null!;
}
