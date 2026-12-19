using DAL.Data;
using Domain.Entities;
using Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace DAL.Repository
{
    public class OrderRepositorySQL : IRepository<Order>
    {
        private readonly AppDbContext _db;

        public OrderRepositorySQL(AppDbContext db) { _db = db; }

        public void Create(Order item)
        {
            _db.Orders.Add(item);
        }

        public void Update(Order item)
        {
            _db.Entry(item).State = EntityState.Modified;
        }

        public void Delete(Order item)
        {
            _db.Orders.Remove(item);
        }

        public async Task<List<Order>> FindAsync(Expression<Func<Order, bool>> predicate)
        {
            return await GetQuery().Where(predicate).ToListAsync();
        }

        public async Task<Order?> FirstOrDefaultAsync(Expression<Func<Order, bool>> predicate)
        {
            return await GetQuery().FirstOrDefaultAsync(predicate);
        }

        public async Task<List<Order>> GetAllAsync()
        {
            return await GetQuery().ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await GetQuery().FirstOrDefaultAsync(item => item.OrderId == id);
        }

        private IQueryable<Order> GetQuery()
        {
            return _db.Orders
                .Include(order => order.Buyer)
                .Include(order => order.DiscountCoupon)
                .Include(order => order.OrderItems);
        }
    }
}
