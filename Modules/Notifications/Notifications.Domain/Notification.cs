using Claro.Domain.Models;
using Claro.Domain.ValueObjects;
using Notification.Domain;

namespace Notifications.Domain
{
    public class Notification : AuditableEntity<Guid>, IHasDomainEvent
    {
        public LocalizedString Title { get; set; }

        public LocalizedString Description { get; set; }

        public NotificationType Type { get; set; }

        public string ActionRelativeUrl { get; set; }

        public bool IsRead { get; set; }

        public List<NotificationUser> Users { get; set; }

        public List<DomainEvent> DomainEvents => new();
    }
}
