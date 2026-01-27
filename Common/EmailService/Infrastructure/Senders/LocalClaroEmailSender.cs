using Claro.Application;
using Claro.Application.Common.Models;

namespace EmailService.Infrastructure.Senders
{
    public class LocalClaroEmailSender : IEmailSender
    {
        public Task SendAsync(
            string type,
            string name,
            string email,
            string subject,
            EmailTemplate template)
        {
            var fileName =
                $"{DateTime.Now:yy-MM-dd__HH-mm-ss-tt}-{Guid.NewGuid().ToString("N")[..4]}";

            //using var emailLogger = new LoggerConfiguration()
            //    .WriteTo.File($"Logs/Emails/{fileName}.html")
            //    .CreateLogger();

            //var htmlBody = LocalizedStringDto.Empty;

            //emailLogger.Information(
            //    "Type: {Type} To: {To}; Subject: {Subject}; {Body}; {Text}",
            //    type,
            //    email,
            //    subject,
            //    htmlBody,
            //    template.Content);

            return Task.CompletedTask;
        }

        public Task SendAsync(string name, string email, string subject, EmailTemplate template) => throw new NotImplementedException();

        public Task SendAsync(string name, string email, string subject, EmailTemplate template, string htmlTemplate) => throw new NotImplementedException();

        public Task SendAsync(
            string type,
            string name,
            string email,
            string subject,
            EmailTemplate template,
            string htmlTemplate)
        {
            var fileName =
                $"{DateTime.Now:yy-MM-dd__HH-mm-ss-tt}-{Guid.NewGuid().ToString("N")[..4]}";

            //using var emailLogger = new LoggerConfiguration()
            //    .WriteTo.File($"Logs/Emails/{fileName}.html")
            //    .CreateLogger();

            //var htmlBody = LocalizedStringDto.Empty;

            //emailLogger.Information(
            //    "Type: {Type} To: {To}; Subject: {Subject}; {Body}; {Text}",
            //    type,
            //    email,
            //    subject,
            //    htmlBody,
            //    template);

            return Task.CompletedTask;
        }
    }
}
