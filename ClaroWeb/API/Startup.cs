using API.Configurations;
using API.Configurations.Swagger;
using API.Filters;
using API.Services;
using Claro.Application;
using Claro.Application.Common.Interfaces;
using Claro.Infrastructure;
using Claro.Infrastructure.Middleware;
using Hangfire;
using Hangfire.Dashboard;
using MessageBroker.Infrastructure;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Net.Http.Headers;

namespace API
{
    /// <summary>
    /// Configure the web app
    /// </summary>
    public static class Startup
    {
        /// <summary>
        /// </summary>
        /// <param name="context"></param>
        public static void Cache(StaticFileResponseContext context)
        {
            var headers = context.Context.Response.GetTypedHeaders();

            headers.CacheControl = new CacheControlHeaderValue
            {
                Public = true,
                MaxAge = TimeSpan.FromDays(value: 10)
            };
        }

        /// <summary>
        /// Configure the all services
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        /// <param name="env"></param>
        /// <returns></returns>
        public static IServiceCollection ConfigureServices(
            this IServiceCollection services,
            IConfiguration configuration,
            IHostEnvironment env)
        {
            services.AddAuthorization();

            services.AddSwaggerConfigurationServices();

            services.AddCompression();

            services.AddHttpContextAccessor();
            services.AddResponseCaching();
            services.AddMemoryCache();
            services.RateLimiter();

            services.AddApplication();

            services.AddInfrastructure(configuration, env);

            services.AddAllModules(configuration, env);

            services.AddApiCors(configuration);
            services.ConfigureLocalization();
            services.ConfigureMvcApi();

            services.AddVersioning();

            services.AddSingleton<ICurrentUserService, CurrentUserService>();

            services.AddMassTransitConfiguration(configuration, env);
            return services;
        }

        /// <summary>
        /// </summary>
        /// <param name="app"></param>
        /// <param name="configuration"></param>
        /// <param name="env"></param>
        /// <returns></returns>
        public static WebApplication ConfigureTheApp(
            this WebApplication app,
            IConfiguration configuration,
            IHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseHsts();
            }

            if (env.IsProduction())
            {
                app.UseCors("AllowOrigin");
            }
            else
            {
                app.UseCors(c => c.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
            }

            app.AddSwaggerConfigurationApp();
            app.AddScalarConfigurationApp();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseHttpsRedirection();

            app.UseHealthChecks("/health");
            app.UseHttpsRedirection();

            app.UseResponseCaching();
            app.UseResponseCompression();

            app.UseMiddleware<DomainEventMiddleware>();

            app.UseStaticFiles(new StaticFileOptions { OnPrepareResponse = Cache });

            app.UseSerilog();

            app.UseRouting();

            app.UseRequestLocalization();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseRateLimiter();


            app.Use((context, next) =>
            {
                context.Features.Get<IHttpMaxRequestBodySizeFeature>()!.MaxRequestBodySize = 134_217_728L;
                return next.Invoke();
            });

            if (!env.IsProduction())
            {
                app.UseHangfireDashboard("/Hangfire");
            }

            app.MapEndpoints(() => new[] { new HangfireDashboardAuthorizationFilter() });


            //app.FireAllEventsAndForget(recurringJobManager, serviceProvider);


            return app;
        }

        /// <summary>
        /// Map end point to controller
        /// </summary>
        /// <param name="app"></param>
        /// <param name="hangfireAuthorizationFilters"></param>
        /// <param name="useSpa"></param>
        /// <param name="useProxy"></param>
        public static void MapEndpoints(
            this IApplicationBuilder app,
            Func<IEnumerable<IDashboardAuthorizationFilter>> hangfireAuthorizationFilters,
            bool useSpa = false,
            bool useProxy = false)
            => app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();

                endpoints.MapHealthChecks("/api/Health");

                endpoints.MapHangfireDashboard(
                    "/api/BackgroundJobs",
                    new DashboardOptions
                    {
                        DashboardTitle = "Background Jobs",
                        Authorization = hangfireAuthorizationFilters()
                    }
                );
            });
    }
}
