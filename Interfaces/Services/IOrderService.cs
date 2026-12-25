using Interfaces.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Interfaces.Services
{
    public interface IOrderService
    {
        Task<List<OrderDTO>> GetOrderHistoryAsync(int buyerId);
    }
}
