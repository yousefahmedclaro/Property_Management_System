using Claro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Notifications.Infrastructure.Configurations
{
    public class NotificationConfiguration : DomainDrivenEntityConfiguration<Domain.Notification>
    {
        public override void Configure(EntityTypeBuilder<Domain.Notification> entity)
        {
            base.Configure(entity);

            entity.OwnsLocalizedString(c => c.Title, 100);

            entity.OwnsLocalizedString(c => c.Description, 500);

            entity.Property(c => c.ActionRelativeUrl).HasMaxLength(500);

            entity.OwnsMany(c => c.Users, builder => builder.ToJson());
        }
    }
}
