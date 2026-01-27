using Claro.Application.Common.Models;

namespace Claro.Application
{
    public interface IEmailSender
    {
        Task SendAsync(string type, string name, string email, string subject, EmailTemplate template);

        Task SendAsync(string name, string email, string subject, EmailTemplate template);
        Task SendAsync(string name, string email, string subject, EmailTemplate template, string htmlTemplate);

        Task SendAsync(
            string type,
            string name,
            string email,
            string subject,
            EmailTemplate template,
            string htmlTemplate);
    }
}
