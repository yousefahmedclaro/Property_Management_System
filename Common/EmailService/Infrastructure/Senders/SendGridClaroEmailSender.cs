using Claro.Application;
using Claro.Application.Common.Interfaces;
using Claro.Application.Common.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace EmailService.Infrastructure.Senders
{
    public class SendGridEmailSender(
        IRazorRendererService renderer,
        IOptions<SendGridConfig> options,
        ILogger<SendGridEmailSender> logger)
        : IEmailSender
    {
        private readonly SendGridConfig _config = options.Value;

        public async Task SendAsync(string type, string name, string email, string subject, EmailTemplate template)
        {
            var client   = new SendGridClient(_config.ApiKey);
            var from     = new EmailAddress(_config.FromEmail, _config.FromName);
            var to       = new EmailAddress(email, name);
            var body     = await renderer.RenderAsync("Basic.cshtml", template);
            var msg      = MailHelper.CreateSingleEmail(from, to, subject, string.Empty, body);
            var response = await client.SendEmailAsync(msg).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogCritical("Failed to Send Email to @{email}", email);
            }
        }

        public Task SendAsync(string name, string email, string subject, EmailTemplate template) => SendAsync("", name, email, subject, template);

        public Task SendAsync(string name, string email, string subject, EmailTemplate template, string htmlTemplate) => SendAsync("", name, email, subject, template, htmlTemplate);


        public async Task SendAsync(
            string type,
            string name,
            string email,
            string subject,
            EmailTemplate template,
            string htmlTemplate)
        {
            var client   = new SendGridClient(_config.ApiKey);
            var from     = new EmailAddress(_config.FromEmail, _config.FromName);
            var to       = new EmailAddress(email, name);
            var body     = await renderer.RenderAsync($"{htmlTemplate}.cshtml", template);
            var msg      = MailHelper.CreateSingleEmail(from, to, subject, string.Empty, body);
            var response = await client.SendEmailAsync(msg).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogCritical("Failed to Send Email to @{email}", email);
            }
        }
    }
}
