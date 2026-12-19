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
    public class DiscountCouponRepositorySQL : IRepository<DiscountCoupon>
    {
        private readonly AppDbContext _db;

        public DiscountCouponRepositorySQL(AppDbContext db) { _db = db; }

        public void Create(DiscountCoupon item)
        {
            _db.DiscountCoupons.Add(item);
        }

        public void Update(DiscountCoupon item)
        {
            _db.Entry(item).State = EntityState.Modified;
        }

        public void Delete(DiscountCoupon item)
        {
            _db.DiscountCoupons.Remove(item);
        }

        public async Task<List<DiscountCoupon>> FindAsync(Expression<Func<DiscountCoupon, bool>> predicate)
        {
            return await GetQuery().Where(predicate).ToListAsync();
        }

        public async Task<DiscountCoupon?> FirstOrDefaultAsync(Expression<Func<DiscountCoupon, bool>> predicate)
        {
            return await GetQuery().FirstOrDefaultAsync(predicate);
        }

        public async Task<List<DiscountCoupon>> GetAllAsync()
        {
            return await GetQuery().ToListAsync();
        }

        public async Task<DiscountCoupon?> GetByIdAsync(int id)
        {
            return await GetQuery().FirstOrDefaultAsync(item => item.DiscountCouponId == id);
        }

        private IQueryable<DiscountCoupon> GetQuery()
        {
            return _db.DiscountCoupons;
        }
    }
}
