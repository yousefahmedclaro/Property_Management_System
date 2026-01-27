using Claro.Application.Common.Interfaces;
using Claro.Infrastructure.Configurations;
using Claro.Infrastructure.Services;
using Claro.Infrastructure.Services.CacheServices;
using Claro.Infrastructure.Services.SmsServices;
using EmailService;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

#pragma warning disable CS0618 // Type or member is obsolete


namespace Claro.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration,
            IHostEnvironment env)
        {
            services.ConfigureHangfire(configuration);

            services.ConfigureRedis(configuration);

            services.ConfigureEmails(configuration);

            services.ConfigureCloudlareStorage(configuration);

            services.ConfigureServices();

            services.AddApplicationInsights(configuration, env);

            services.ConfigureMediatR();


            return services;
        }

        public static void ConfigureServices(
            this IServiceCollection services)
        {
            services.AddScoped<DomainEventService>();

            services.AddScoped<IRazorRendererService, RazorRendererService>();

            services.AddScoped<IDomainEventService, DomainEventService>();

            services.AddTransient<IDateTime, DateTimeService>();

            services.AddScoped<IClaroSender, Sender>();

            services.AddScoped<ISmsService, SmsService>();
        }


        public static void AddApplicationInsights(
            this IServiceCollection services,
            IConfiguration configuration,
            IHostEnvironment env)
        {
            if (env.IsProduction())
            {
                services.AddApplicationInsightsTelemetry(
                    ops =>
                    {
                        ops.DeveloperMode = false;
                        ops.ApplicationVersion = "1.0";
                        ops.InstrumentationKey = configuration["ApplicationInsights:InstrumentationKey"];
                    });
            }
        }
    }
}
