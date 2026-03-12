using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Utils.Wrappers
{

    public abstract class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly DbContext _db;
        protected readonly DbSet<T> _set;

        protected GenericRepository(DbContext db)
        {
            _db = db;
            _set = _db.Set<T>();
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> expression = null)
        {
            if (expression == null)
            {
                return await _set.AnyAsync();
            }
            else
            {
                return await _set.AnyAsync(expression);
            }
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>> expression = null)
        {
            if (expression == null)
            {
                return await _set.CountAsync();
            }
            else
            {
                return await _set.CountAsync(expression);
            }
        }

        public void DeleteAll()
        {
            _set.RemoveRange(_set);
        }

        public void DeleteMany(IEnumerable<T> entities)
        {
            _set.RemoveRange(entities);
        }

        public void DeleteOne(T entity)
        {
            _set.Remove(entity);
        }

        public async Task<T> FindByIdAsync(object id)
        {
            return await _set.FindAsync(id);
        }

        public async Task<T> FindFirstAsync(Expression<Func<T, bool>> expression = null)
        {
            if (expression == null)
            {
                return await _set.FirstOrDefaultAsync();
            }
            else
            {
                return await _set.FirstOrDefaultAsync(expression);
            }
        }

        public async Task<IEnumerable<T>> FindManyAsync(Expression<Func<T, bool>> expression = null, params string[] includes)
        {
            var data = expression == null ? _set : _set.Where(expression);

            foreach (var include in includes)
            {
                // Sırayla JOIN işlemi burada yapılacaktır.
                data = data.Include(include);
            }

            return await data.ToListAsync();
        }

        public void InsertMany(IEnumerable<T> entities)
        {
            _set.AddRange(entities);
        }

        public void InsertOne(T entity)
        {
            _set.Add(entity);
        }

        public void UpdateMany(IEnumerable<T> entities)
        {
            _db.Entry(entities).State = EntityState.Modified;
        }

        public void UpdateOne(T entity)
        {
            _db.Entry(entity).State = EntityState.Modified;
        }
    }
}
