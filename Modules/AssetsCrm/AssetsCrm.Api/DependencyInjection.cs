using PropertyCrm.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace PropertyCrm.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddAssetCrmModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSovereignFundOfEgyptInfrastructure(configuration);
        return services;
    }
}
