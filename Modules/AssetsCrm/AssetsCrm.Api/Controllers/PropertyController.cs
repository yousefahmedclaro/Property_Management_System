using Asp.Versioning;
using Claro.Application.Common.Models;
using Common.Api;
using Microsoft.AspNetCore.Mvc;
using PropertyCrm.Application.Commands.Property;
using PropertyCrm.Application.Models.Property;
using PropertyCrm.Application.Queries.Property;

namespace PropertyCrm.Api.Controllers
{
    [ApiVersion(1)]
    public class PropertyController : ApiControllerBaseAdminPanel
    {
        [HttpGet("[action]")]
        public Task<ActionResult<PaginatedList<PropertyVm>>> GetPage([FromQuery]PropertyGetPageQuery request, CancellationToken ct)
            => Execute(request, ct);

        [HttpGet("[action]")]
        public Task<ActionResult<PropertyVm>> Get([FromQuery] PropertyGetQuery request, CancellationToken ct)
            => Execute(request, ct);

        [HttpPost]
        public Task<ActionResult<HttpResult<string>>> Post(PropertyPostCommand request, CancellationToken ct)
            => Execute(request);

        [HttpPut]
        public Task<ActionResult<HttpResult<string>>> Put(PropertyPutCommand request, CancellationToken ct)
            => Execute(request);

        [HttpDelete]
        public Task<ActionResult<HttpResult<string>>> Delete(PropertyDeleteCommand request, CancellationToken ct)
            => Execute(request);
    }
}
