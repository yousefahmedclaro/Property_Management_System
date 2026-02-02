using PropertyCrm.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace PropertyCrm.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddSovereignFundOfEgyptInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<PropertyCRMDbContext>(
                ops =>
                {
                    ops.UseSqlServer(
                        configuration.GetConnectionString("DefaultConnection"),
                        o =>
                        {
                            o.MigrationsAssembly(typeof(PropertyCRMDbContext).Assembly.FullName);
                            o.MigrationsHistoryTable(
                                HistoryRepository.DefaultTableName,
                                "PropertyCRM");
                        });
                });

            services.AddScoped<IPropertyCrmDbContext, PropertyCRMDbContext>();

            services.AddSovereignFundOfEgyptApplication(configuration);

            return services;
        }
    }
}
