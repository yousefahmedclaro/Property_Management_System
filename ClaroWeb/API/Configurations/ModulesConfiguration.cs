using PropertyCrm.Api;
using Identity.Api;

using Notifications.Api;



namespace API.Configurations
{
    /// <summary>
    /// Configure all modules module
    /// </summary>
    public static class ModulesConfiguration
    {
        public static IServiceCollection AddAllModules(
            this IServiceCollection services,
            IConfiguration configuration,
            IHostEnvironment env)
        {
            services.AddIdentityModule(configuration, env);


            services.AddAssetCrmModule(configuration);

            services.AddNotificationsModule(configuration);


            return services;
        }

    }
}
