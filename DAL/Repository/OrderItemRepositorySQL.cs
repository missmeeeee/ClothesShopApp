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
    public class OrderItemRepositorySQL : IRepository<OrderItem>
    {
        private readonly AppDbContext _db;

        public OrderItemRepositorySQL(AppDbContext db) { _db = db; }

        public void Create(OrderItem item)
        {
            _db.OrderItems.Add(item);
        }

        public void Update(OrderItem item)
        {
            _db.Entry(item).State = EntityState.Modified;
        }

        public void Delete(OrderItem item)
        {
            _db.OrderItems.Remove(item);
        }

        public async Task<List<OrderItem>> FindAsync(Expression<Func<OrderItem, bool>> predicate)
        {
            return await GetQuery().Where(predicate).ToListAsync();
        }

        public async Task<OrderItem?> FirstOrDefaultAsync(Expression<Func<OrderItem, bool>> predicate)
        {
            return await GetQuery().FirstOrDefaultAsync(predicate);
        }

        public async Task<List<OrderItem>> GetAllAsync()
        {
            return await GetQuery().ToListAsync();
        }

        public async Task<OrderItem?> GetByIdAsync(int id)
        {
            return await GetQuery().FirstOrDefaultAsync(item => item.OrderItemId == id);
        }

        private IQueryable<OrderItem> GetQuery()
        {
            return _db.OrderItems
                .Include(item => item.ClothesParams)
                    .ThenInclude(param => param.Clothes);
        }
    }
}
