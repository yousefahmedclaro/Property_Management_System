using System;
using System.Threading.Tasks;
using Claro.Application.Common.Enums;
using Claro.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Caching.Memory;

namespace Claro.Infrastructure.Services.CacheServices
{
    public class MemoryCacheService : ICacheService
    {
        private readonly IMemoryCache _cache;

        public MemoryCacheService(IMemoryCache cache) => _cache = cache;

        public object Get(string key)
        {
            var exists = _cache.TryGetValue(key, out var token);

            return exists ? token : null;
        }


        public void Add(string key, object content) => _cache.Set(key, content);


        public void Remove(string key) => _cache.Remove(key);

        public void Remove(TokenType type, string userId) => _cache.Remove(GenerateTokenKey(type, userId));

        private static string GenerateTokenKey(TokenType type, string userId) => $"{type.ToString().ToLower()}-{userId}";


        public Task<T> GetData<T>(string key) => Task.FromResult((T) Get(key));


        public Task SetData<T>(string key, T value, DateTimeOffset expirationTime)
          {
            Add(key, value);

            return Task.CompletedTask;
          }
          
        public Task RemoveData(string key)
        {
            Remove(key);
            return Task.CompletedTask;
        }
    }
}
