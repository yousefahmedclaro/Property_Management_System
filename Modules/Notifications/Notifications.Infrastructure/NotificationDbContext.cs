using Claro.Application;
using Claro.Application.Common.Interfaces;
using Claro.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Notifications.Application;

namespace Notifications.Infrastructure
{
    public class NotificationDbContext(
        IApplicationUserService currentUserService,
        IDateTime dateTime,
        DbContextOptions<NotificationDbContext> options,
        IHttpContextAccessor httpContextAccessor)
        : ClaroDbContext<NotificationDbContext>(currentUserService, dateTime, options, httpContextAccessor),
            INotificationDbContext
    {
        public DbSet<Domain.Notification> Notifications => Set<Domain.Notification>();
    }
}
