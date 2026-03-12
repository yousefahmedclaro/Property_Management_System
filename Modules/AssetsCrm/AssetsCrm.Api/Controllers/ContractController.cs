using Asp.Versioning;
using Claro.Application.Common.Models;
using Claro.Domain;
using Common.Api;
using Common.Api.Attributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PropertyCrm.Application.Commands.Contract;
using PropertyCrm.Application.Models.Contract;
using PropertyCrm.Application.Queries.Contract;

namespace PropertyCrm.Api.Controllers
{
    [ApiVersion(1)]
    [Authorize]
    public class ContractController : ApiControllerBaseAdminPanel
    {

        [HttpGet("[action]")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<PaginatedList<ContractVm>>> GetPage(
            [FromQuery] ContractGetPageQuery request,
            CancellationToken ct)
            => Execute(request, ct); 

        [HttpGet("[action]")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<ContractVm>> Get(
            [FromQuery] ContractGetQuery request,
            CancellationToken ct)
            => Execute(request, ct);

        [HttpGet("[action]")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<List<PropertyContractsVm>>> GetPropertyContracts(
            [FromQuery] PropertyContractsGetListQuery request,
            CancellationToken ct)
            => Execute(request, ct);

        [HttpPost]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Post(ContractPostCommand request)
            => Execute(request);

        [HttpPut]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Put(ContractPutCommand request)
            => Execute(request);

        [HttpDelete]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Delete([FromQuery]ContractDeleteCommand request)
            => Execute(request);
    }
}
