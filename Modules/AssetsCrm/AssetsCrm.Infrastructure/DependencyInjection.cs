using AssetsCrm.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AssetsCrm.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddSovereignFundOfEgyptInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<AssetsCrmDbContext>(
                ops =>
                {
                    ops.UseSqlServer(
                        configuration.GetConnectionString("DefaultConnection"),
                        o =>
                        {
                            o.MigrationsAssembly(typeof(AssetsCrmDbContext).Assembly.FullName);
                            o.MigrationsHistoryTable(
                                HistoryRepository.DefaultTableName,
                                "PropertyCRM");
                        });
                });

            services.AddScoped<IPropertyCrmDbContext, AssetsCrmDbContext>();

            services.AddSovereignFundOfEgyptApplication(configuration);

            return services;
        }
    }
}
