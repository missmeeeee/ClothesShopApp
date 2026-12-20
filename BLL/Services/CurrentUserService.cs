using Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        public int? BuyerId { get; set; }

        public bool IsAuthenticated => BuyerId.HasValue;
    }
}
