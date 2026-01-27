using System;
using System.Threading;
using System.Threading.Tasks;
using Claro.Application.Common;
using Claro.Application.Common.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Claro.Infrastructure.Pipeline
{
    public class CacheSettings
    {
        public int CacheTime { get; set; }
    }

    public class CachingBehavior<TRequest, TResponse>(
        ICacheService cache,
        IOptions<CacheSettings> settings,
        IHttpContextAccessor httpContextAccessor)
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : ICacheableQuery, IRequest<TResponse>
    {
        private readonly CacheSettings _settings = settings.Value;

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            TResponse response;

            if (request.IsNotCache || _settings.CacheTime == 0)
            {
                return await next();
            }

            var cacheCode = request.CacheKey + " " + GetCurrentLanguage();

            async Task<TResponse> GetResponseAndAddToCache()
            {
                response = await next();

                var cacheTime = request.CacheTime ?? DateTimeOffset.Now.AddMinutes(_settings.CacheTime);

                await cache.SetData(cacheCode, response, cacheTime);

                return response;
            }

            var cachedResponse = await cache.GetData<TResponse>(cacheCode);

            if (cachedResponse != null)
            {
                return cachedResponse;
            }

            response = await GetResponseAndAddToCache();

            return response;
        }


        private string GetCurrentLanguage()
        {
            var header = httpContextAccessor.HttpContext?.Request.Headers["Accept-Language"].ToString();

            if (string.IsNullOrEmpty(header))
            {
                header = "en";
            }

            return header;
        }
    }
}
