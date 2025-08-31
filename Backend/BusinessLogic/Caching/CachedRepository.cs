using System.Linq.Expressions;
using DataAccess.Repositories;
using BusinessLogic.Interfaces;

namespace BusinessLogic.Caching
{
    public class CachedRepository<T> : IRepository<T> where T : class
    {
        private readonly IRepository<T> inner;
        private readonly ICacheService cache;
        private readonly string typeKey = typeof(T).Name;

        public CachedRepository(IRepository<T> inner, ICacheService cache)
        {
            this.inner = inner;
            this.cache = cache;
        }

        public async Task<T?> GetAsync(int id)
        {
            string key = GetKey(id);
            var cached = cache.Get<T>(key);
            if (cached != null) return cached;

            var entity = await inner.GetAsync(id);
            if (entity != null)
                cache.Set(key, entity);

            return entity;
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            string key = GetAllKey();
            var cached = cache.Get<IEnumerable<T>>(key);
            if (cached != null) return cached;

            var list = await inner.GetAllAsync();
            cache.Set(key, list);
            return list;
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await inner.FindAsync(predicate); // skipping custom query caching
        }

        public async Task AddAsync(T entity)
        {
            await inner.AddAsync(entity);
            InvalidateAllCache(); // Only GetAll needs to be invalidated
        }

        public void Remove(T entity)
        {
            if (TryGetEntityId(entity, out var id))
            {
                cache.Remove(GetKey(id));
            }

            inner.Remove(entity);
            InvalidateAllCache();
        }

        public void Update(T entity)
        {
            if (TryGetEntityId(entity, out var id))
            {
                cache.Remove(GetKey(id));
            }

            inner.Update(entity);
        }

        private string GetKey(int id) => $"{typeKey}_Get_{id}";
        private string GetAllKey() => $"{typeKey}_GetAll";

        private void InvalidateAllCache()
        {
            cache.Remove(GetAllKey());
        }

        /// <summary>
        /// Try to extract 'Id' from the entity. Assumes the entity has a public 'Id' property.
        /// </summary>
        private bool TryGetEntityId(T entity, out int id)
        {
            id = 0;
            var prop = typeof(T).GetProperty("Id");
            if (prop == null || prop.PropertyType != typeof(int))
                return false;

            var value = prop.GetValue(entity);
            if (value == null) return false;

            id = (int)value;
            return true;
        }
    }
}