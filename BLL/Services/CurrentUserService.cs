using Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private int? _buyerId;
        public event EventHandler? BuyerChanged;

        public int? BuyerId
        {
            get => _buyerId;
            set
            {
                if (_buyerId == value) return;
                _buyerId = value;
                BuyerChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public bool IsAuthenticated => BuyerId.HasValue;
    }
}
