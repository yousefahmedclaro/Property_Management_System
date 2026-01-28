using Common.Api;
using Microsoft.AspNetCore.Mvc;
using PropertyCrm.Application.Commands.Buyer;

namespace PropertyCrm.Api.Controllers
{
    public class RenterController : ApiControllerBaseAdminPanel
    {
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
