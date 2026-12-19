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
    public class UserRepositorySQL : IRepository<User>
    {
        private readonly AppDbContext _db;

        public UserRepositorySQL(AppDbContext db) { _db = db; }

        public void Create(User item)
        {
            _db.Users.Add(item);
        }

        public void Update(User item)
        {
            _db.Entry(item).State = EntityState.Modified;
        }

        public void Delete(User item)
        {
            _db.Users.Remove(item);
        }

        public async Task<List<User>> FindAsync(Expression<Func<User, bool>> predicate)
        {
            return await GetQuery().Where(predicate).ToListAsync();
        }

        public async Task<User?> FirstOrDefaultAsync(Expression<Func<User, bool>> predicate)
        {
            return await GetQuery().FirstOrDefaultAsync(predicate);
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await GetQuery().ToListAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await GetQuery().FirstOrDefaultAsync(item => item.UserId == id);
        }

        private IQueryable<User> GetQuery()
        {
            return _db.Users
                .Include(buyers => buyers.Buyer)
                .Include(workers => workers.Worker)
                .Include(admins => admins.Administrator);
        }
    }
}
