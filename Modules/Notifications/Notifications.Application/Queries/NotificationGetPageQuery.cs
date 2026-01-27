using Claro.Application.Common.Extensions;
using Claro.Application.Common.Interfaces;
using Claro.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Notifications.Application.Models;

namespace Notifications.Application.Queries;

public class NotificationGetPageQuery : PagingOptionsRequest, IRequest<PaginatedList<NotificationVm>>
{
    public class Validator : PagingOptionsValidator<NotificationGetPageQuery> { }

    public class Handler(INotificationDbContext context, ICurrentUserService userService) : IRequestHandler<NotificationGetPageQuery, PaginatedList<NotificationVm>>
    {
        public Task<PaginatedList<NotificationVm>> Handle(NotificationGetPageQuery request, CancellationToken cancellationToken)
        => context.Notifications
            .AsNoTracking()
            .Where(c => c.Users.Any(user => user.UserId.ToString() == userService.Id))
            .ToPaginatedListAsync(request, cancellationToken)
            .ProjectTo<NotificationVm, Domain.Notification>();
    }

}
