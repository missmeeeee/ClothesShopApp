using System;
using System.Collections.Generic;
using System.Text;

namespace Interfaces.Services
{
    public interface ICurrentUserService
    {
        event EventHandler? BuyerChanged;
        int? BuyerId { get; set; }
        bool IsAuthenticated { get; }
    }
}
