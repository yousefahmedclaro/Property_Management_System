using Notifications.Domain;

namespace Notifications.Application.Models;

public class NotificationVm
{
    public string Title { get; set; }

    public string Description { get; set; }

    public NotificationType Type { get; set; }

    public string ActionRelativeUrl { get; set; }

    public bool IsRead { get; set; }

    public static NotificationVm Create(Domain.Notification notification) => new()
    {
        Title = notification.Title,
        Description = notification.Description,
        Type = NotificationType.Info,
        ActionRelativeUrl = notification.ActionRelativeUrl,
        IsRead = notification.IsRead
    };
}
