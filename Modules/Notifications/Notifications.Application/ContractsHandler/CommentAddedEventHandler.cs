using PropertyCrm.Contract.Events;
using Claro.Application.Common.Interfaces;
using Claro.Domain.ValueObjects;
using Identity.Contract.Queries;
using MassTransit;
using Notification.Domain;
using Notifications.Domain;

namespace Notifications.Application.ContractsHandler;

public class CommentAddedEventHandler(INotificationDbContext dbContext, IClaroSender sender) : IConsumer<CommentAddedEvent>
{
    public async Task Consume(ConsumeContext<CommentAddedEvent> context)
    {

        var titleEn = "New comment added";

        var titleAr = "تم إضافة تعليق جديد";

        var descriptionEn = $"New comment added it was {context.Message.Text}";

        var descriptionAr = $"تعليق جديد و هو {context.Message.Text}";

        var admins = await sender.Send(new AdminsAccountGetQuery());

        var notification = new Domain.Notification
        {
            Title             = new LocalizedString(titleEn, titleAr),
            Description       = new LocalizedString(descriptionEn, descriptionAr),
            Type              = NotificationType.Warning,
            ActionRelativeUrl = $"asset/{context.Message.AssetId}",
            IsRead            = false,
            Users             = admins.Select(c => new NotificationUser
            {
                UserId = c.Id,
                Email  = c.Email
            }).ToList()
        };

        dbContext.Notifications.Add(notification);

        await dbContext.SaveChangesAsync(CancellationToken.None);
    }
}
