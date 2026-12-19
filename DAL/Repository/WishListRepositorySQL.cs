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
    public class WishListRepositorySQL : IRepository<WishlistClothe>
    {
        private readonly AppDbContext _db;

        public WishListRepositorySQL(AppDbContext db) { _db = db; }

        public void Create(WishlistClothe item)
        {
            _db.WishlistClothes.Add(item);
        }

        public void Update(WishlistClothe item)
        {
            _db.Entry(item).State = EntityState.Modified;
        }

        public void Delete(WishlistClothe item)
        {
            _db.WishlistClothes.Remove(item);
        }

        public async Task<List<WishlistClothe>> FindAsync(Expression<Func<WishlistClothe, bool>> predicate)
        {
            return await GetQuery().Where(predicate).ToListAsync();
        }

        public async Task<WishlistClothe?> FirstOrDefaultAsync(Expression<Func<WishlistClothe, bool>> predicate)
        {
            return await GetQuery().FirstOrDefaultAsync(predicate);
        }

        public async Task<List<WishlistClothe>> GetAllAsync()
        {
            return await GetQuery().ToListAsync();
        }

        public async Task<WishlistClothe?> GetByIdAsync(int id)
        {
            return await GetQuery().FirstOrDefaultAsync(item => item.WishlistId == id);
        }

        private IQueryable<WishlistClothe> GetQuery()
        {
            return _db.WishlistClothes
                .Include(item => item.Clothes)
                    .ThenInclude(clothes => clothes.ClothesParams)
                .Include(item => item.Clothes)
                    .ThenInclude(clothes => clothes.Category);
        }
    }
}
