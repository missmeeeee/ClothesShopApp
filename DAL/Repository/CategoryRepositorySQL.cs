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
    public class CategoryRepositorySQL : IRepository<Category>
    {
        private readonly AppDbContext _db;

        public CategoryRepositorySQL(AppDbContext db) { _db = db; }

        public void Create(Category item)
        {
            _db.Categories.Add(item);
        }

        public void Update(Category item)
        {
            _db.Entry(item).State = EntityState.Modified;
        }

        public void Delete(Category item)
        {
            _db.Categories.Remove(item);
        }

        public async Task<List<Category>> FindAsync(Expression<Func<Category, bool>> predicate)
        {
            return await GetQuery().Where(predicate).ToListAsync();
        }

        public async Task<Category?> FirstOrDefaultAsync(Expression<Func<Category, bool>> predicate)
        {
            return await GetQuery().FirstOrDefaultAsync(predicate);
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await GetQuery().ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await GetQuery().FirstOrDefaultAsync(item => item.CategoryId == id);
        }

        private IQueryable<Category> GetQuery()
        {
            return _db.Categories
                .Include(category => category.ParentCategory)
                .Include(category => category.InverseParentCategory);

        }
    }
}
