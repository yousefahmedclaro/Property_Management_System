using Claro.Application.Common.Interfaces;
using Claro.Infrastructure.Pipeline;
using Claro.Infrastructure.Services.CacheServices;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace Claro.Infrastructure.Configurations
{
    public static class CacheConfigurationConfiguration
    {
        public static void ConfigureRedis(this IServiceCollection services, IConfiguration configuration)
        {
            //Caching Behavior
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(CachingBehavior<,>));

            //services.Configure<CacheSettings>(configuration.GetSection("CacheSettings"));

            ////redis
            //var multiplexer = ConnectionMultiplexer.Connect(configuration["RedisURL"] ?? "");
            //services.AddSingleton<IConnectionMultiplexer>(multiplexer);

            //services.AddStackExchangeRedisCache(options =>
            //{
            //    options.Configuration = configuration["RedisURL"] ?? "";
            //    options.InstanceName = configuration["InstanceName"] ?? "";
            //});

            services.AddScoped<ICacheService, MemoryCacheService>();
        }
    }
}
