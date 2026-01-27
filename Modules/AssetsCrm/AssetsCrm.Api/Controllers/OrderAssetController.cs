using Asp.Versioning;
using AssetsCrm.Application.Commands.OrderAsset;
using AssetsCrm.Application.Commands.Studies;
using AssetsCrm.Application.Models.OrderAsset;
using AssetsCrm.Application.Queries.OrderAsset;
using Claro.Application.Common.Models;
using Claro.Domain;
using Common.Api;
using Common.Api.Attributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetsCrm.Api.Controllers
{
    //[Authorize]
    [ApiVersion(1)]
    public class OrderAssetController : ApiControllerBaseAdminPanel
    {

        [HttpGet("[action]")]
        //[RoleAuthorize(Role.Admin)]

        public Task<ActionResult<PaginatedList<OrderAssetVm>>> GetPage(
            [FromQuery]OrderAssetGetPageQuery request, CancellationToken ct)
            => Execute(request, ct);

        [HttpGet]
        public Task<ActionResult<OrderAssetVm>> Get(
            [FromQuery] OrderAssetGetQuery request, CancellationToken ct)
            => Execute(request, ct);

        [HttpPost]
        public Task<ActionResult<HttpResult<string>>> Post([FromBody] OrderAssetPostCommand request)
            => Execute(request);

        [HttpPut("{id}")]
        //[RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Put(OrderAssetPutCommand request)
            => Execute(request);

        [HttpDelete("Delete")]
        //[RoleAuthorize(Role.Admin)]

        public Task<ActionResult<HttpResult<string>>> Delete([FromQuery] OrderAssetDeleteCommand request)
            => Execute(request);

    }
}
