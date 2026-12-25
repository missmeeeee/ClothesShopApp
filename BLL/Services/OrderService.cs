using Interfaces.DTO;
using Interfaces.Repositories;
using Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IDbRepository _db;

        public OrderService(IDbRepository db) { _db = db; }

        public async Task<List<OrderDTO>> GetOrderHistoryAsync(int buyerId)
        {
            var orders = await _db.Orders.FindAsync(order => order.BuyerId == buyerId);

            return orders
                .OrderByDescending(order => order.OrderDate)
                .Select(order => new OrderDTO
                {
                    OrderId = order.OrderId,
                    OrderDate = order.OrderDate,
                    Status = order.Status,
                    TotalPrice = order.TotalPrice ?? (order.Subtotal - order.DiscountAmount)
                }).ToList();
        }
    }
}
