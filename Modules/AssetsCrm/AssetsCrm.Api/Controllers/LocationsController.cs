using Asp.Versioning;
using Claro.Application.Common.Models;
using Claro.Domain;
using Common.Api;
using Common.Api.Attributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PropertyCrm.Application.Commands.Location;
using PropertyCrm.Application.Models.Locations;
using PropertyCrm.Application.Queries.Location;

namespace PropertyCrm.Api.Controllers
{
    [ApiVersion(1)]
    [Authorize]
    public class LocationsController : ApiControllerBaseAdminPanel
    {
        [HttpGet("GetPage")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<PaginatedList<LocationVm>>> GetPage(
       [FromQuery] LocationsGetPageQuery request,
       CancellationToken ct)
       => Execute(request, ct);

        [HttpGet("Get")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<LocationVm>> Get(
            [FromQuery] LocationGetQuery request,
            CancellationToken ct)
            => Execute(request, ct);

        [HttpGet("GetLookupList")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<List<LocationShortVm>>> GetLookupList(
            [FromQuery] LocationGetLookupListQuery request,
            CancellationToken ct)
            => Execute(request, ct);

        [HttpGet("GetChildLocations")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<List<LocationShortVm>>> GetChildLocations(
            [FromQuery] LocationGetChildQuery request,
            CancellationToken ct)
            => Execute(request, ct);

        [HttpPost("Post")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Post(LocationPostCommand request)
            => Execute(request);

        [HttpPut("Put")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Put(LocationPutCommand request)
            => Execute(request);

        [HttpDelete]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Delete([FromQuery]LocationDeleteCommand request)
            => Execute(request);
    }
}
