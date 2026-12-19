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
    public class WorkerRepositorySQL : IRepository<Worker>
    {
        private readonly AppDbContext _db;

        public WorkerRepositorySQL(AppDbContext db) { _db = db; }

        public void Create(Worker item)
        {
            _db.Workers.Add(item);
        }

        public void Update(Worker item)
        {
            _db.Entry(item).State = EntityState.Modified;
        }

        public void Delete(Worker item)
        {
            _db.Workers.Remove(item);
        }

        public async Task<List<Worker>> FindAsync(Expression<Func<Worker, bool>> predicate)
        {
            return await GetQuery().Where(predicate).ToListAsync();
        }

        public async Task<Worker?> FirstOrDefaultAsync(Expression<Func<Worker, bool>> predicate)
        {
            return await GetQuery().FirstOrDefaultAsync(predicate);
        }

        public async Task<List<Worker>> GetAllAsync()
        {
            return await GetQuery().ToListAsync();
        }

        public async Task<Worker?> GetByIdAsync(int id)
        {
            return await GetQuery().FirstOrDefaultAsync(item => item.WorkerId == id);
        }

        private IQueryable<Worker> GetQuery()
        {
            return _db.Workers
                .Include(worker => worker.User);
        }
    }
}
