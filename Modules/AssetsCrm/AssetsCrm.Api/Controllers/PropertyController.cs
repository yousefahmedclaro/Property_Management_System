using Asp.Versioning;
using Claro.Application.Common.Models;
using Claro.Domain;
using Common.Api;
using Common.Api.Attributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PropertyCrm.Application.Commands.Property;
using PropertyCrm.Application.Models.Property;
using PropertyCrm.Application.Queries.Property;

namespace PropertyCrm.Api.Controllers
{
    [ApiVersion(1)]
    [Authorize]
    public class PropertyController : ApiControllerBaseAdminPanel
    {
        [HttpGet("[action]")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<PaginatedList<PropertyVm>>> GetPage([FromQuery]PropertyGetPageQuery request, CancellationToken ct)
            => Execute(request, ct);

        [HttpGet("[action]")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<PropertyVm>> Get([FromQuery] PropertyGetQuery request, CancellationToken ct)
            => Execute(request, ct);

        [RoleAuthorize(Role.Admin)]
        [HttpGet("[action]")]
        public Task<ActionResult<List<PropertyShortVm>>> GetLookupList([FromQuery]PropertyGetLookupListQuery request, CancellationToken ct)
            => Execute(request, ct);


        [HttpPost]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Post(PropertyPostCommand request)
            => Execute(request);

        [HttpPut]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Put(PropertyPutCommand request)
            => Execute(request);

        [HttpDelete]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Delete([FromQuery]PropertyDeleteCommand request)
            => Execute(request);
    }
}
