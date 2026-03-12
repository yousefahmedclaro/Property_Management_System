using Asp.Versioning;
using Claro.Application.Common.Models;
using Claro.Domain;
using Common.Api;
using Common.Api.Attributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PropertyCrm.Application.Commands.Buyer;
using PropertyCrm.Application.Models.Renter;
using PropertyCrm.Application.Queries.Renter;

namespace PropertyCrm.Api.Controllers
{
    [ApiVersion(1)]
    [Authorize]
    public class RenterController : ApiControllerBaseAdminPanel
    {

        [HttpGet("[action]")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<PaginatedList<RenterVm>>> GetPage([FromQuery]RenterGetPageQuery request, CancellationToken ct)
            => Execute(request, ct);

        [HttpGet("[action]")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<RenterVm>> Get([FromQuery]RenterGetQuery request, CancellationToken ct)
            => Execute(request, ct);

        [HttpGet("[action]")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<List<RenterShortVm>>> GetLookupList([FromQuery]RenterGetLookupListQuery request, CancellationToken ct)
            => Execute(request, ct);


        [HttpPost]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Post(RenterPostCommand request)
            => Execute(request);

        [HttpPut]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Put(RenterPutCommand request)
            => Execute(request);

        [HttpDelete]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Delete([FromQuery]RenterDeleteCommand request)
            => Execute(request);
    }
}
