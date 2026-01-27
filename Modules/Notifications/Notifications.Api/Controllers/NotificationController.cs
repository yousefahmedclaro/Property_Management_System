using Asp.Versioning;
using Claro.Application.Common.Models;
using Common.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Notifications.Application.Models;
using Notifications.Application.Queries;

namespace Notifications.Api.Controllers;

[ApiVersion(1)]
[Authorize]
public class NotificationController : ApiControllerBaseAdminPanel
{

    [HttpGet("[action]")]
    public Task<ActionResult<PaginatedList<NotificationVm>>> GetPage(
        [FromQuery] NotificationGetPageQuery query,
        CancellationToken ct)
        => Execute(query, ct);
}
