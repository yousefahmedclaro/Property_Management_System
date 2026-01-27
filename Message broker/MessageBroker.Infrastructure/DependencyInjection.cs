using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace MessageBroker.Infrastructure
{
    public static class DependencyInjection
    {
        private static readonly List<Assembly> ConsumersAssemblies = new();

        public static IServiceCollection AddConsumerAssembly(this IServiceCollection services, Assembly assembly)
        {
            ConsumersAssemblies.Add(assembly);

            return services;
        }

        public static List<Assembly> GetConsumersAssemblies(this IServiceCollection services) => ConsumersAssemblies;
    }
}
