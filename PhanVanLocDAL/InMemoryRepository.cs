using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace PhanVanLocDAL
{
    public class InMemoryRepository<T> : IRepository<T> where T : class
    {
        protected readonly List<T> _items;

        public InMemoryRepository(List<T> list)
        {
            _items = list ?? new List<T>();
        }

        public IEnumerable<T> GetAll() => _items.ToList();

        public T? GetById(int id)
        {
            var prop = typeof(T).GetProperties().FirstOrDefault(p =>
                string.Equals(p.Name, "Id", StringComparison.OrdinalIgnoreCase) ||
                p.Name.EndsWith("ID", StringComparison.OrdinalIgnoreCase) ||
                p.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase));

            if (prop == null) return null;
            return _items.FirstOrDefault(i => {
                var val = prop.GetValue(i);
                return val != null && Convert.ToInt32(val) == id;
            });
        }

        public IEnumerable<T> Find(Expression<Func<T, bool>> predicate)
        {
            if (predicate == null) return Enumerable.Empty<T>();
            var func = predicate.Compile();
            return _items.Where(func).ToList();
        }

        public T? FirstOrDefault(Expression<Func<T, bool>> predicate)
        {
            if (predicate == null) return null;
            var func = predicate.Compile();
            return _items.FirstOrDefault(func);
        }

        public int Count() => _items.Count;
        public int Count(Expression<Func<T, bool>> predicate) => _items.Count(predicate.Compile());
        public bool Any(Expression<Func<T, bool>> predicate) => _items.Any(predicate.Compile());

        public void Add(T entity)
        {
            _items.Add(entity);
        }

        public void AddRange(IEnumerable<T> entities)
        {
            _items.AddRange(entities);
        }

        public void Update(T entity)
        {
            // no-op by default
        }

        public void UpdateRange(IEnumerable<T> entities)
        {
            // no-op
        }

        public void Remove(T entity)
        {
            _items.Remove(entity);
        }

        public void RemoveRange(IEnumerable<T> entities)
        {
            foreach (var e in entities.ToList()) _items.Remove(e);
        }

        public void RemoveById(int id)
        {
            var item = GetById(id);
            if (item != null) _items.Remove(item);
        }

        public System.Threading.Tasks.Task<int> SaveChangesAsync() => System.Threading.Tasks.Task.FromResult(0);
        public int SaveChanges() => 0;
    }
}
