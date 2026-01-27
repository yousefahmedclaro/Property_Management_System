using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MessageBroker.Infrastructure
{
    public static class MassTransitConfiguration
    {
        public static void AddMassTransitConfiguration(
            this IServiceCollection services,
            IConfiguration configuration,
            IHostEnvironment env)
            => services.AddMassTransit(mass =>
            {
                mass.SetKebabCaseEndpointNameFormatter();

                mass.AddConsumers(services.GetConsumersAssemblies().ToArray());

                mass.UsingAzureServiceBus((context, cfg) =>
                {
                    cfg.Host(configuration["AzureServiceBus"]);

                    cfg.ConfigureEndpoints(context);
                });

                //mass.UsingInMemory((context, configurator)
                //    =>
                //{
                //    configurator.ConfigureEndpoints(context);
                //    configurator.UseConcurrencyLimit(10);
                //});
            });
    }
}
