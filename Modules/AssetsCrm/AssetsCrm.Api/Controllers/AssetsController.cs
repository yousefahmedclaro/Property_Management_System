using Asp.Versioning;
using AssetsCrm.Application.Commands;
using AssetsCrm.Application.Commands.Assets;
using AssetsCrm.Application.Commands.Comments;
using AssetsCrm.Application.Commands.Values;
using AssetsCrm.Application.Models.Assets;
using AssetsCrm.Application.Queries.Assets;
using Claro.Application.Common.Models;
using Claro.Domain;
using Common.Api;
using Common.Api.Attributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetsCrm.Api.Controllers;

[ApiVersion(1)]
//[Authorize]
public class AssetsController : ApiControllerBaseAdminPanel
{
    [HttpGet("[action]")]
    public Task<ActionResult<PaginatedList<AssetDto>>> GetPage(
        [FromQuery] AssetsGetPageQuery query,
        CancellationToken ct)
        => Execute(query, ct);


    [HttpGet("[action]")]
    public Task<ActionResult<List<CompanyGroup>>> GetList(
        CancellationToken ct)
        => Execute(new AssetsGetListQuery(), ct);

    //[RoleAuthorize(Role.Admin)]
    [HttpGet("GetLookUpList")]

    public Task<ActionResult<List<AssetLookupVM>>> GetLookUpList(CancellationToken ct)
        => Execute(new AssetGetLookUpListQuery(), ct);

    [HttpGet]
    public Task<ActionResult<AssetDto>> Get(
        [FromQuery] AssetsGetQuery query,
        CancellationToken ct)
        => Execute(query, ct);


    [HttpGet("[action]")]
    public Task<ActionResult<AssetVm>> GetShortAsset(
        [FromQuery] AssetsShortGetQuery query,
        CancellationToken ct)
        => Execute(query, ct);


    [HttpPost]
    //[RoleAuthorize(Role.Admin)]
    public Task<ActionResult<HttpResult<string>>> Post(AssetsPostCommand command) => Execute(command);

    [HttpPost("[action]")]
    //[RoleAuthorize(Role.Admin)]
    public Task<ActionResult<HttpResult<string>>> PostValue(ValuesPostCommand command) => Execute(command);

    [HttpPost("[action]")]
    //[RoleAuthorize(Role.Admin)]
    public Task<ActionResult<HttpResult<string>>> PostFile(AttachmentsPostCommand command) => Execute(command);

    [HttpPost("[action]")]
    public Task<ActionResult> PostComment(CommentPostCommand command) => Execute(command);


    [HttpPut("[action]")]
    //[RoleAuthorize(Role.Admin)]
    public Task<ActionResult> PutValue(ValuesPutCommand command) => Execute(command);


    [HttpPut]
    //[RoleAuthorize(Role.Admin)]
    public Task<ActionResult> Put(AssetsPutCommand command) => Execute(command);

    [HttpPut("[action]")]
    //[RoleAuthorize(Role.Admin)]
    public Task<ActionResult> CommentPutIsResolve(CommentPutIsResolve command) => Execute(command);


    [HttpDelete("[action]")]
    //[RoleAuthorize(Role.Admin)]
    public Task<ActionResult> DeleteAsset([FromQuery] AssetsDeleteCommand command) => Execute(command);

    [HttpDelete("[action]")]
    //[RoleAuthorize(Role.Admin)]
    public Task<ActionResult> DeleteValue([FromQuery] ValuesDeleteCommand command) => Execute(command);
}
