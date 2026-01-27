using System.Reflection;
using Claro.Application;
using EmailService.Infrastructure;
using EmailService.Infrastructure.Senders;
using MessageBroker.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EmailService
{
    public static class DependencyInjection
    {
        public static void ConfigureEmails(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<SendGridConfig>(config =>
            {
                config.ApiKey = configuration["SendGrid:ApiKey"];
                config.FromEmail = configuration["SendGrid:FromEmail"];
                config.FromName = configuration["SendGrid:FromName"];
            });

            services.AddScoped<IEmailSender, SendGridEmailSender>();

            services.AddConsumerAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
