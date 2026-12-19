using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class Administrator
{
    public int AdministratorId { get; set; }

    public string UserLogin { get; set; } = null!;

    public virtual User UserLoginNavigation { get; set; } = null!;
}
