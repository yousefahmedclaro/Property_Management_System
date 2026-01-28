using System;
using System.Collections.Generic;
using System.Text;
using Asp.Versioning;
using Common.Api;
using Microsoft.AspNetCore.Mvc;
using PropertyCrm.Application.Commands.Property;

namespace PropertyCrm.Api.Controllers
{
    [ApiVersion(1)]
    public class PropertyController
    {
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
