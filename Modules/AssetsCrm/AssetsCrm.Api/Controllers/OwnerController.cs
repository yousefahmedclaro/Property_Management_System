using Asp.Versioning;
using Common.Api;
using Microsoft.AspNetCore.Mvc;
using PropertyCrm.Application.Commands.Owner;
using PropertyCrm.Application.Commands.Owners;

namespace PropertyCrm.Api.Controllers
{
    [ApiVersion(1)]

    public class OwnerController : ApiControllerBaseAdminPanel
    {
        [HttpPost]
        public Task<ActionResult<HttpResult<string>>> Post(OwnerPostCommand request, CancellationToken ct)
            => Execute(request);

        [HttpPut]
        public Task<ActionResult<HttpResult<string>>> Put(OwnerPutCommand request, CancellationToken ct)
            => Execute(request);

        [HttpDelete]
        public Task<ActionResult<HttpResult<string>>> Delete(OwnerDeleteCommand request, CancellationToken ct)
            => Execute(request);
    }
}
