using System.Reflection;
using FluentValidation;
using MessageBroker.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AssetsCrm.Application
{
    public static class DependencyInjection
    {
        public static void AddSovereignFundOfEgyptApplication(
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
