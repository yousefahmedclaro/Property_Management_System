using System;
using System.Text;
using System.Threading.Tasks;
using Claro.Application.Common.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;

namespace Claro.Infrastructure.Services.CacheServices
{
    public class CacheService : ICacheService
    {
        private readonly IDistributedCache _db;

        public CacheService(IDistributedCache db) => _db = db;

        public async Task<T> GetData<T>(string key)
        {
            var valueBytes = await _db.GetAsync(key);

            if (valueBytes is null)
            {
                return default;
            }

            var value = Encoding.UTF8.GetString(valueBytes);

            return !string.IsNullOrEmpty(value) ? JsonConvert.DeserializeObject<T>(value) : default;
        }

        public async Task SetData<T>(string key, T value, DateTimeOffset expirationTime)
        {
            var serializedValue = JsonConvert.SerializeObject(value,
                new JsonSerializerSettings
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                });

            var valueBytes = Encoding.UTF8.GetBytes(serializedValue);

            var expiryTime = expirationTime.DateTime.Subtract(DateTime.Now);

            var x = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiryTime
            };

            await _db.SetAsync(key, valueBytes, x);
        }

        public Task RemoveData(string key) => _db.RemoveAsync(key);
    }
}
