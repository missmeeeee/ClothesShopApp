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
    public class AdministratorRepositorySQL : IRepository<Administrator>
    {
        private readonly AppDbContext _db;

        public AdministratorRepositorySQL(AppDbContext db) { _db = db; }

        public void Create(Administrator item)
        {
            _db.Administrators.Add(item);
        }

        public void Update(Administrator item)
        {
            _db.Entry(item).State = EntityState.Modified;
        }

        public void Delete(Administrator item)
        {
            _db.Administrators.Remove(item);
        }

        public async Task<List<Administrator>> FindAsync(Expression<Func<Administrator, bool>> predicate)
        {
            return await GetQuery().Where(predicate).ToListAsync();
        }

        public async Task<Administrator?> FirstOrDefaultAsync(Expression<Func<Administrator, bool>> predicate)
        {
            return await GetQuery().FirstOrDefaultAsync(predicate);
        }

        public async Task<List<Administrator>> GetAllAsync()
        {
            return await GetQuery().ToListAsync();
        }

        public async Task<Administrator?> GetByIdAsync(int id)
        {
            return await GetQuery().FirstOrDefaultAsync(item => item.AdministratorId == id);
        }

        private IQueryable<Administrator> GetQuery()
        {
            return _db.Administrators
                .Include(admin => admin.User);
        }
    }
}
