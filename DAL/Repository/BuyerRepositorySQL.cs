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
    public class BuyerRepositorySQL : IRepository<Buyer>
    {
        private readonly AppDbContext _db;

        public BuyerRepositorySQL(AppDbContext db) { _db = db; }
        public void Create(Buyer item)
        {
            _db.Buyers.Add(item);
        }
        public void Update(Buyer item)
        {
            _db.Entry(item).State = EntityState.Modified;
        }

        public void Delete(Buyer item)
        {
            _db.Buyers.Remove(item);
        }

        public async Task<List<Buyer>> FindAsync(Expression<Func<Buyer, bool>> predicate)
        {
            return await GetQuery().Where(predicate).ToListAsync();
        }

        public async Task<Buyer?> FirstOrDefaultAsync(Expression<Func<Buyer, bool>> predicate)
        {
            return await GetQuery().FirstOrDefaultAsync(predicate);
        }

        public async Task<List<Buyer>> GetAllAsync()
        {
            return await GetQuery().ToListAsync();
        }

        public async Task<Buyer?> GetByIdAsync(int id)
        {
            return await GetQuery().FirstOrDefaultAsync(item => item.BuyerId == id);
        }

        private IQueryable<Buyer> GetQuery()
        {
            return _db.Buyers
                .Include(buyers => buyers.User);
        }

    }
}
