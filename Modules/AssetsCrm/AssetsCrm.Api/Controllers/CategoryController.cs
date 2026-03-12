using Asp.Versioning;
using Claro.Application.Common.Models;
using Claro.Domain;
using Common.Api;
using Common.Api.Attributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PropertyCrm.Application.Commands.Category;
using PropertyCrm.Application.Models.Category;
using PropertyCrm.Application.Queries.Category;

namespace PropertyCrm.Api.Controllers
{
    [ApiVersion(1)]
    [Authorize]
    public class CategoryController : ApiControllerBaseAdminPanel
    {
        [HttpGet("[action]")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<PaginatedList<CategoryVm>>> GetPage(
            [FromQuery] CategoriesGetPageQuery request,
            CancellationToken ct)
            => Execute(request, ct);

        [HttpGet("[action]")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<CategoryVm>> Get(
            [FromQuery] CategoryGetQuery request,
            CancellationToken ct)
            => Execute(request, ct);

        [HttpGet("[action]")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<List<CategoryShortVm>>> GetLookupList(
            [FromQuery] CategoryGetLookupListQuery request,
            CancellationToken ct)
            => Execute(request, ct);

        [HttpPost]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Post(CategoryPostCommand request)
            => Execute(request);

        [HttpPut]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Put(CategoryPutCommand request)
            => Execute(request);

        [HttpDelete]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> Delete([FromQuery]CategoryDeleteCommand request)
            => Execute(request);
    }
}
