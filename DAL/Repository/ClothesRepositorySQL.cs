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
    public class ClothesRepositorySQL : IRepository<Clothe>
    {
        private readonly AppDbContext _db;

        public ClothesRepositorySQL(AppDbContext db) { _db = db; }

        public void Create(Clothe item)
        {
            _db.Clothes.Add(item);
        }

        public void Update(Clothe item)
        {
            _db.Entry(item).State = EntityState.Modified;
        }

        public void Delete(Clothe item)
        {
            _db.Clothes.Remove(item);
        }

        public async Task<List<Clothe>> FindAsync(Expression<Func<Clothe, bool>> predicate)
        {
            return await GetQuery().Where(predicate).ToListAsync();
        }

        public async Task<Clothe?> FirstOrDefaultAsync(Expression<Func<Clothe, bool>> predicate)
        {
            return await GetQuery().FirstOrDefaultAsync(predicate);
        }

        public async Task<List<Clothe>> GetAllAsync()
        {
            return await GetQuery().ToListAsync();
        }

        public async Task<Clothe?> GetByIdAsync(int id)
        {
            return await GetQuery().FirstOrDefaultAsync(item => item.ClothesId == id);
        }

        private IQueryable<Clothe> GetQuery()
        {
            return _db.Clothes
                .Include(clothes => clothes.Category)
                .Include(clothes => clothes.ClothesParams);
        }
    }
}
