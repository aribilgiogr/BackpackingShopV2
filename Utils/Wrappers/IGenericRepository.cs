using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Utils.Wrappers
{
    public interface IGenericRepository<T> where T : class
    {
        // Create:
        void InsertOne(T entity);
        void InsertMany(IEnumerable<T> entities);

        // Read: Bu yapılar büyük verilerde hız kazanmak için eşzamanlı (async/asenkron) kullanılır.
        Task<T> FindByIdAsync(object id);
        Task<T> FindFirstAsync(Expression<Func<T, bool>> expression = null);
        Task<IEnumerable<T>> FindManyAsync(Expression<Func<T, bool>> expression = null, params string[] includes); // Where filtresi (linq) eklenmiş hali, includes ile JOIN yapmaya başlarız.

        // Update:
        void UpdateOne(T entity);
        void UpdateMany(IEnumerable<T> entities);

        // Delete:
        void DeleteOne(T entity);
        void DeleteMany(IEnumerable<T> entities);
        void DeleteAll();

        // Misc.
        Task<int> CountAsync(Expression<Func<T, bool>> expression = null);
        Task<bool> AnyAsync(Expression<Func<T, bool>> expression = null);
    }
}
