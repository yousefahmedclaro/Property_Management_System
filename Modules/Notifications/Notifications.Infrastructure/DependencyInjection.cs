using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Notifications.Application;

namespace Notifications.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddNotificationsInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<NotificationDbContext>(
                ops =>
                {
                    ops.UseSqlServer(configuration
                            .GetConnectionString("DefaultConnection"),
                        o =>
                        {
                            o.MigrationsAssembly(typeof(NotificationDbContext).Assembly.FullName);
                            o.MigrationsHistoryTable(
                                HistoryRepository.DefaultTableName,
                                "Notification");
                        });
                });

            services.AddScoped<INotificationDbContext, NotificationDbContext>();

            services.AddNotificationApplication(configuration);

            return services;
        }
    }
}
