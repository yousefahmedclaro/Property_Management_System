using AssetsCrm.Infrastructure;
using Claro.Infrastructure;
using Data_Migration.Services;
using Identity.Api;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

class Program
{
    static async Task Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsetting.json", optional: false, reloadOnChange: true)
            .Build();

        var env = new MockHostEnvironment();

        var services = new ServiceCollection();

        services.AddLogging(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Information);
        });

        services.AddSingleton<IHttpContextAccessor, MockHttpContextAccessor>();

        services.AddHttpContextAccessor();

        services.AddIdentityModule(configuration, env);

        services.AddInfrastructure(configuration, env);

        services.AddSovereignFundOfEgyptInfrastructure(configuration);

        services.AddDbContext<PropertyCRMDbContext>((sp, options) =>
        {
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sqlOptions => sqlOptions.EnableRetryOnFailure()
            );
        });

        services.AddScoped<MigrationService>();

        var serviceProvider = services.BuildServiceProvider();

        using (var scope = serviceProvider.CreateScope())
        {
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var sourceConnString = configuration.GetConnectionString("DefaultConnection");

            var targetConnString = configuration.GetConnectionString("TargetConnection");

            var sourceDb = scope.ServiceProvider.GetRequiredService<PropertyCRMDbContext>();

            var targetServices = new ServiceCollection();

            targetServices.AddLogging(builder =>
            {
                builder.AddConsole();
                builder.SetMinimumLevel(LogLevel.Warning);
            });

            targetServices.AddSingleton<IHttpContextAccessor, MockHttpContextAccessor>();

            targetServices.AddHttpContextAccessor();

            var targetConfig = new ConfigurationBuilder()
                    .AddConfiguration(configuration)
                    .AddInMemoryCollection(new Dictionary<string, string>
                    {
                        ["ConnectionStrings:DefaultConnection"] = targetConnString
                    })
                    .Build();

            targetServices.AddIdentityModule(targetConfig, env);

            targetServices.AddInfrastructure(targetConfig, env);

            targetServices.AddSovereignFundOfEgyptInfrastructure(targetConfig);

            var targetServiceProvider = targetServices.BuildServiceProvider();

            var targetScope = targetServiceProvider.CreateScope();

            var targetDb = targetScope.ServiceProvider.GetRequiredService<PropertyCRMDbContext>();

            var migrationService = scope.ServiceProvider.GetRequiredService<MigrationService>();

            await migrationService.ExecuteMigrationAsync(sourceDb, targetDb);

            await targetDb.DisposeAsync();

            targetScope.Dispose();

            targetServiceProvider.Dispose();
        }
    }

    public class MockHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = "Development";
        public string ApplicationName { get; set; } = "Data_Migration";
        public string ContentRootPath { get; set; } = Directory.GetCurrentDirectory();
        public IFileProvider ContentRootFileProvider { get; set; } = null!;
    }

    public class MockHttpContextAccessor : IHttpContextAccessor
    {
        public HttpContext HttpContext { get; set; } = new DefaultHttpContext();
    }
}
