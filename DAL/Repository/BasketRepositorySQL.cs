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
    public class BasketRepositorySQL : IRepository<BasketsClothe>
    {
        private AppDbContext _db;
        public BasketRepositorySQL(AppDbContext db) { this._db = db; }

        public void Create(BasketsClothe item)
        {
            _db.BasketsClothes.Add(item);
        }

        public void Delete(BasketsClothe item)
        {
            _db.BasketsClothes.Remove(item);
        }

        public void Update(BasketsClothe item)
        {
            _db.Entry(item).State = EntityState.Modified;
        }

        public async Task<List<BasketsClothe>> FindAsync(Expression<Func<BasketsClothe, bool>> predicate)
        {
            return await GetQuery().Where(predicate).ToListAsync();
        }

        public async Task<BasketsClothe?> FirstOrDefaultAsync(Expression<Func<BasketsClothe, bool>> predicate)
        {
            return await GetQuery().FirstOrDefaultAsync(predicate);
        }

        public async Task<List<BasketsClothe>> GetAllAsync()
        {
            return await GetQuery().ToListAsync();
        }

        public async Task<BasketsClothe?> GetByIdAsync(int id)
        {
            return await GetQuery().FirstOrDefaultAsync(item => item.BasketId == id);
        }
        private IQueryable<BasketsClothe> GetQuery()
        {
            return _db.BasketsClothes.Include(item => item.ClothesParams).ThenInclude(param => param.Clothes).ThenInclude(clothes => clothes.Category);
        }
    }
}
