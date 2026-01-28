using Asp.Versioning;
using Claro.Application.Common.Models;
using Common.Api;
using Microsoft.AspNetCore.Mvc;
using PropertyCrm.Application.Commands.Buyer;
using PropertyCrm.Application.Models.Renter;
using PropertyCrm.Application.Queries.Renter;

namespace PropertyCrm.Api.Controllers
{
    [ApiVersion(1)]
    public class RenterController : ApiControllerBaseAdminPanel
    {

        [HttpGet("[action]")]
        public Task<ActionResult<PaginatedList<RenterVm>>> GetPage([FromQuery]RenterGetPageQuery request, CancellationToken ct)
            => Execute(request, ct);

        [HttpGet("[action]")]
        public Task<ActionResult<RenterVm>> Get([FromQuery]RenterGetQuery request, CancellationToken ct)
            => Execute(request, ct);

        [HttpPost]
        public Task<ActionResult<HttpResult<string>>> Post(RenterPostCommand request, CancellationToken ct)
            => Execute(request);

        [HttpPut]
        public Task<ActionResult<HttpResult<string>>> Put(RenterPutCommand request, CancellationToken ct)
            => Execute(request);

        [HttpDelete]
        public Task<ActionResult<HttpResult<string>>> Delete(RenterDeleteCommand request, CancellationToken ct)
            => Execute(request);
    }
}
