using System.Text.Json;
using StackExchange.Redis;
using BusinessLogic.Interfaces;

namespace BusinessLogic.Services
{
    public class RedisCacheService : ICacheService
    {
        private readonly IDatabase redisDb;
        private const string CacheKeysSet = "Cache_Keys";

        public RedisCacheService(IConnectionMultiplexer connection)
        {
            redisDb = connection.GetDatabase();
        }

        public T? Get<T>(string key)
        {
            var value = redisDb.StringGet(key);
            return value.HasValue ? JsonSerializer.Deserialize<T>(value!) : default;
        }

        public void Set<T>(string key, T value, TimeSpan? expiration = null)
        {
            var json = JsonSerializer.Serialize(value);
            redisDb.StringSet(key, json, expiration ?? TimeSpan.FromMinutes(10));
            redisDb.SetAdd(CacheKeysSet, key);
        }

        public void Remove(string key)
        {
            redisDb.KeyDelete(key);
            redisDb.SetRemove(CacheKeysSet, key);
        }

        public void InvalidateByPrefix(string prefix)
        {
            var keys = redisDb.SetMembers(CacheKeysSet)
                .Select(k => k.ToString())
                .Where(k => k.StartsWith(prefix));

            foreach (var key in keys)
                redisDb.KeyDelete(key);
        }
    }
}