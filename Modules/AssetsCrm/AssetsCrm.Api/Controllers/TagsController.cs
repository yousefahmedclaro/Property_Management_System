using AssetsCrm.Application.Commands.Tags;
using AssetsCrm.Application.Models.Tags;
using AssetsCrm.Application.Queries.Tags;
using Claro.Application.Common.Models;
using Common.Api;
using Microsoft.AspNetCore.Mvc;

namespace AssetsCrm.Api.Controllers
{
    public class TagsController : ApiControllerBaseAdminPanel
    {
        [HttpGet("[action]")]
        public Task<ActionResult<PaginatedList<TagDto>>> GetPage(
            [FromQuery] TagsGetPageQuery query,
            CancellationToken ct)
            => Execute(query, ct);

        [HttpPost]
        public Task<ActionResult<HttpResult<string>>> Post(TagsPostCommand command)
            => Execute(command);

        [HttpPut]
        public Task<ActionResult<HttpResult<string>>> Put([FromQuery] TagsPutCommand command)
            => Execute(command);

        [HttpDelete]
        public Task<ActionResult<HttpResult<string>>> Delete([FromQuery] TagsDeleteCommand command)
            => Execute(command);
    }
}
