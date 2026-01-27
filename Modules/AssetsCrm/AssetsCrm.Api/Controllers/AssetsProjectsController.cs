using Asp.Versioning;
using AssetsCrm.Application.Commands.Projects;
using AssetsCrm.Application.Models.Projects;
using AssetsCrm.Application.Queries.Projects;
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
    public class AssetsProjectsController : ApiControllerBaseAdminPanel
    {
        [HttpGet("[action]")]
        //[RoleAuthorize(Role.Admin)]

        public Task<ActionResult<PaginatedList<AssetProjectDto>>> GetPage(
            [FromQuery] AssetProjectGetPageQuery query,
            CancellationToken ct)
            => Execute(query, ct);

        [HttpGet("[action]")]
        public Task<ActionResult<List<AssetProjectVm>>> GetList(
            CancellationToken ct)
            => Execute(new AssetProjectGetListQuery(), ct);


        [HttpGet("[action]")]
        public Task<ActionResult<List<AssetProjectShortVm>>> GetLookUpList(
            CancellationToken ct)
            => Execute(new AssetProjectGetLookUpListQuery(), ct);

        [HttpPost]
        //[RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Post(AssetProjectPostCommand command) => Execute(command);

        [HttpPut]
        //[RoleAuthorize(Role.Admin)]
        public Task<ActionResult> Put(AssetProjectPutCommand command) => Execute(command);

        [HttpDelete]
        //[RoleAuthorize(Role.Admin)]
        public Task<ActionResult> Delete([FromQuery] AssetProjectDeleteCommand command) => Execute(command);
    }
}
