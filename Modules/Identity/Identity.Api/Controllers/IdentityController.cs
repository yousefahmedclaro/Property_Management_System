using Asp.Versioning;
using Claro.Application.Common.Models;
using Claro.Domain;
using Common.Api;
using Common.Api.Attributes;
using Identity.Application.Commands;
using Identity.Application.Commons.Models;
using Identity.Application.Models;
using Identity.Application.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Api.Controllers
{
    [ApiVersion(1)]
    //[Authorize]
    public class IdentityController : ApiControllerBaseAdminPanel
    {
        [HttpGet("[action]")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult<PaginatedList<UserDto>>> GetPage(
            [FromQuery] UsersGetPageQuery query,
            CancellationToken ct)
            => Execute(query, ct);


        [HttpGet]
        public Task<ActionResult<UserDto>> Get(
            CancellationToken ct)
            => Execute(new UserGetQuery(), ct);

        [HttpPost("[action]")]
        //[RoleAuthorize(Role.Admin)]
        public Task<ActionResult<HttpResult<string>>> PostUser(UserPostCommand command) => Execute(command);

        [HttpPut("[action]")]
        [RoleAuthorize(Role.Admin)]
        public Task<ActionResult> PutUser(UserPutCommand command) => Execute(command);


        [HttpPut("[action]")]
        [AllowAnonymous]
        public Task<ActionResult<AuthResponse>> LogIn(LoginCommand command, CancellationToken ct) => Execute(command, ct);


        [HttpPut("[action]")]
        [AllowAnonymous]
        public Task<ActionResult<AuthResponse>> RefreshToken(RefreshTokenCommand command, CancellationToken ct) => Execute(command, ct);


        [HttpPut("[action]")]
        public Task<ActionResult> PutUserPhoto([FromForm] UserPutPhotoCommand command, CancellationToken ct) => Execute(command);
    }
}
