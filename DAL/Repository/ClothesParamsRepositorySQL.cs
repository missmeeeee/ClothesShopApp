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
    public class ClothesParamsRepositorySQL : IRepository<ClothesParam>
    {
        private readonly AppDbContext _db;

        public ClothesParamsRepositorySQL(AppDbContext db) { _db = db; }

        public void Create(ClothesParam item)
        {
            _db.ClothesParams.Add(item);
        }

        public void Update(ClothesParam item)
        {
            _db.Entry(item).State = EntityState.Modified;
        }

        public void Delete(ClothesParam item)
        {
            _db.ClothesParams.Remove(item);
        }

        public async Task<List<ClothesParam>> FindAsync(Expression<Func<ClothesParam, bool>> predicate)
        {
            return await GetQuery().Where(predicate).ToListAsync();
        }

        public async Task<ClothesParam?> FirstOrDefaultAsync(Expression<Func<ClothesParam, bool>> predicate)
        {
            return await GetQuery().FirstOrDefaultAsync(predicate);
        }

        public async Task<List<ClothesParam>> GetAllAsync()
        {
            return await GetQuery().ToListAsync();
        }

        public async Task<ClothesParam?> GetByIdAsync(int id)
        {
            return await GetQuery().FirstOrDefaultAsync(item => item.ClothesParamsId == id);
        }

        private IQueryable<ClothesParam> GetQuery()
        {
            return _db.ClothesParams
                .Include(param => param.Clothes)
                .ThenInclude(clothes => clothes.Category);
        }
    }
}
