using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class Worker
{
    public int WorkerId { get; set; }

    public string UserLogin { get; set; } = null!;

    public int CountCards { get; set; }

    public virtual User UserLoginNavigation { get; set; } = null!;
}
