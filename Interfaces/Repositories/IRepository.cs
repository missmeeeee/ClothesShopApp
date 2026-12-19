using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Interfaces.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate); // Найти по выражению
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
        void Create(T item);
        void Update(T item);
        void Delete(T item);
    }
}
