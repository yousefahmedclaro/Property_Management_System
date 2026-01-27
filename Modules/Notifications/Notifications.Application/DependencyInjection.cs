using System.Reflection;
using FluentValidation;
using MessageBroker.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Notifications.Application
{
    public static class DependencyInjection
    {
        public static void AddNotificationApplication(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            services.AddConsumerAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
