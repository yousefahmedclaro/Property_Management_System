using Asp.Versioning;
using Claro.Application.Common.Models;
using Common.Api;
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
        public Task<ActionResult<PaginatedList<OwnerVm>>> GetPage(
            [FromQuery] OwnersGetPageQuery request,
            CancellationToken ct)
            => Execute(request, ct);


        [HttpGet("[action]")]
        public Task<ActionResult<OwnerVm>> Get(
            [FromQuery] OwnerGetQuery request,
            CancellationToken ct)
            => Execute(request, ct);


        [HttpPost]
        public Task<ActionResult<HttpResult<string>>> Post(OwnerPostCommand request, CancellationToken ct)
            => Execute(request);


        [HttpPut]
        public Task<ActionResult<HttpResult<string>>> Put(OwnerPutCommand request, CancellationToken ct)
            => Execute(request);


        [HttpDelete]
        public Task<ActionResult<HttpResult<string>>> Delete(OwnerDeleteCommand request, CancellationToken ct)
            => Execute(request);

    }
}
