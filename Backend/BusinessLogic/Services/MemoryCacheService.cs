using BusinessLogic.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace BusinessLogic.Services
{
    public class MemoryCacheService : ICacheService
    {
        private readonly IMemoryCache cache;

        public MemoryCacheService(IMemoryCache cache)
        {
            this.cache = cache;
        }

        public T? Get<T>(string key)
        {
            return cache.TryGetValue(key, out var value) ? (T?)value : default;
        }

        public void Set<T>(string key, T value, TimeSpan? expiration = null)
        {
            var options = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(10)
            };
            cache.Set(key, value, options);
        }

        public void Remove(string key)
        {
            cache.Remove(key);
        }
    }
}