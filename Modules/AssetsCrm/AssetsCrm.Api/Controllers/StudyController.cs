using Asp.Versioning;
using AssetsCrm.Application.Commands.Studies;
using AssetsCrm.Application.Models.Studies;
using AssetsCrm.Application.Queries.Studies;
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
    public class StudyController : ApiControllerBaseAdminPanel
    {
        [HttpGet("[action]")]
        public Task<ActionResult<PaginatedList<StudyDTO>>> GetPage(
            [FromQuery] StudiesGetPageQuery query,
            CancellationToken ct)
            => Execute(query, ct);

        [HttpGet("[action]")]
        public Task<ActionResult<StudyDTO>> Get(
            [FromQuery] StudiesGetQuery query,
            CancellationToken ct)
            => Execute(query, ct);


        [HttpGet("[action]")]
        //[RoleAuthorize(Role.Admin)]
        public Task<ActionResult<List<StudyShortVm>>> GetLookUpList(
            CancellationToken ct)
            => Execute(new StudyGetLookUpListQuery(), ct);


        [HttpPost]
        //[RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Post([FromQuery]StudiesPostCommand command) => Execute(command);

        [HttpPut]
        //[RoleAuthorize(Role.Admin)]
        public Task<ActionResult> Put(StudiesPutCommand command) => Execute(command);

        [HttpDelete("[action]")]
        //[RoleAuthorize(Role.Admin)]
        public Task<ActionResult> Delete([FromBody] StudiesDeleteCommand command) => Execute(command);

    }
}
