using Asp.Versioning;
using AssetsCrm.Application.Commands.Locations;
using AssetsCrm.Application.Models.Locations;
using AssetsCrm.Application.Queries.Locations;
using Claro.Application.Common.Models;
using Claro.Domain;
using Common.Api;
using Common.Api.Attributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetsCrm.Api.Controllers
{
    [ApiVersion(1)]
    //[Authorize]
    public class AssetsLocationsController : ApiControllerBaseAdminPanel
    {
        [HttpGet("[action]")]
        public Task<ActionResult<PaginatedList<AssetLocationDto>>> GetPage(
            [FromQuery] AssetLocationGetPageQuery query,
            CancellationToken ct)
            => Execute(query, ct);


        [HttpGet("[action]")]
        public Task<ActionResult<List<AssetLocationVm>>> GetList(
            CancellationToken ct)
            => Execute(new AssetLocationGetListQuery(), ct);


        [HttpGet("[action]")]
        //[RoleAuthorize(Role.Admin)]
        public Task<ActionResult<List<AssetLocationShortVm>>> GetLookUpList(
            CancellationToken ct)
            => Execute(new AssetLocationGetLookUpListQuery(), ct);


        [HttpPost]
        //[RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Post(AssetLocationPostCommand command) => Execute(command);


        [HttpPut]
        //[RoleAuthorize(Role.Admin)]
        public Task<ActionResult> Put(AssetLocationPutCommand command) => Execute(command);


        [HttpDelete]
        //[RoleAuthorize(Role.Admin)]
        public Task<ActionResult> Delete([FromQuery] AssetLocationDeleteCommand command) => Execute(command);
    }
}
