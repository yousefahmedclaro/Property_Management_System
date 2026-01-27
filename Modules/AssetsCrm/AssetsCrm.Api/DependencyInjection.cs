using AssetsCrm.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AssetsCrm.Api;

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
