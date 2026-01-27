using Asp.Versioning;
using AssetsCrm.Application.Commands.Companies;
using AssetsCrm.Application.Models.Companies;
using AssetsCrm.Application.Queries.Companies;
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
    public class CompaniesController : ApiControllerBaseAdminPanel
    {
        [HttpGet("[action]")]
        public Task<ActionResult<PaginatedList<CompanyDto>>> GetPage(
            [FromQuery] CompanyGetPageQuery query,
            CancellationToken ct)
            => Execute(query, ct);

        [HttpGet("[action]")]
        public Task<ActionResult<CompanyDto>> Get(
            [FromQuery] CompaniesGetQuery query, CancellationToken ct)
            => Execute(query, ct);

        [HttpGet("[action]")]
        public Task<ActionResult<List<CompanyVm>>> GetList(
            CancellationToken ct)
            => Execute(new CompanyGetListQuery(), ct);


        [HttpGet("[action]")]
        public Task<ActionResult<List<CompanyShortVm>>> GetLookUpList(
            CancellationToken ct)
            => Execute(new CompanyGetLookUpListQuery(), ct);

        [HttpPost]
        //[RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Post(CompanyPostCommand command) => Execute(command);

        [HttpPut]
        //[RoleAuthorize(Role.Admin)]
        public Task<ActionResult> Put([FromBody]CompanyPutCommand command) => Execute(command);

        [HttpDelete]
        //[RoleAuthorize(Role.Admin)]
        public Task<ActionResult> Delete([FromQuery] CompanyDeleteCommand command) => Execute(command);
    }
}
