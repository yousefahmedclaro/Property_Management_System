using System;
using System.Collections.Generic;
using System.Text;
using Asp.Versioning;
using Claro.Application.Common.Models;
using Claro.Domain;
using Common.Api;
using Common.Api.Attributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PropertyCrm.Application.Commands.RentalDurations;
using PropertyCrm.Application.Models.RentalDurations;
using PropertyCrm.Application.Queries.RentalDurations;

namespace PropertyCrm.Api.Controllers
{
    [ApiVersion(1)]
    [Authorize]
    public class RentalDurationController : ApiControllerBaseAdminPanel
    {
        [HttpGet("[action]")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<PaginatedList<RentalDurationVm>>> GetPage(
            [FromQuery] RentalDurationsGetPageQuery request,
            CancellationToken ct)
            => Execute(request, ct);

        [HttpGet("[action]")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<RentalDurationVm>> Get(
            [FromQuery] RentalDurationGetQuery request,
            CancellationToken ct)
            => Execute(request, ct);

        [HttpGet("[action]")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<List<RentalDurationShortVm>>> GetLookupList(
            [FromQuery] RentalDurationGetLookupListQuery request,
            CancellationToken ct)
            => Execute(request, ct);

        [HttpGet("[action]")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<List<RentalDurationShortVm>>> GetPropertyRentalDurations(
            [FromQuery]PropertyRentalDurationGetQuery request, CancellationToken ct)
            =>  Execute(request, ct);


        [HttpPost]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Post(RentalDurationPostCommand request)
            => Execute(request);

        [HttpPut]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Put(RentalDurationPutCommand request)
            => Execute(request);

        [HttpDelete]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Delete([FromQuery]RentalDurationDeleteCommand request)
            => Execute(request);
    }
}
