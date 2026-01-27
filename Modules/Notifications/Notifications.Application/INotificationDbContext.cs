using Claro.Application;
using Microsoft.EntityFrameworkCore;

namespace Notifications.Application
{
    public interface INotificationDbContext : IClaroDbContext
    {
        public DbSet<Domain.Notification> Notifications { get; }
    }
}
