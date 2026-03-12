using Asp.Versioning;
using Claro.Application.Common.Models;
using Claro.Domain;
using Common.Api;
using Common.Api.Attributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PropertyCrm.Application.Commands.Owner;
using PropertyCrm.Application.Commands.Owners;
using PropertyCrm.Application.Models.Owners;
using PropertyCrm.Application.Queries.Owners;

namespace PropertyCrm.Api.Controllers
{
    [ApiVersion(1)]
    [Authorize]

    public class OwnerController : ApiControllerBaseAdminPanel
    {
        [HttpGet("[action]")]
        [RoleAuthorize(Role.Admin)]

        public Task<ActionResult<PaginatedList<OwnerVm>>> GetPage(
            [FromQuery] OwnersGetPageQuery request,
            CancellationToken ct)
            => Execute(request, ct);


        [HttpGet("[action]")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<OwnerVm>> Get(
            [FromQuery] OwnerGetQuery request,
            CancellationToken ct)
            => Execute(request, ct);

        [HttpGet("[action]")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<List<OwnerShortVm>>> GetLookupList([FromQuery]OwnerGetLookupListQuery request, CancellationToken ct)
            => Execute(request, ct);


        [HttpPost]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Post(OwnerPostCommand request)
            => Execute(request);


        [HttpPut]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Put(OwnerPutCommand request)
            => Execute(request);


        [HttpDelete]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Delete([FromQuery]OwnerDeleteCommand request)
            => Execute(request);

    }
}
