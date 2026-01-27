using System.Security.Claims;
using Claro.Application;
using Identity.Infrastructure.Models;
using Microsoft.AspNetCore.Http;

namespace Identity.Infrastructure
{
    public class ApplicationUserService(IHttpContextAccessor httpContextAccessor) : IApplicationUserService
    {
        private ClaimsPrincipal User => httpContextAccessor.HttpContext?.User;
        public string Id => User?.FindFirstValue(AppClaims.Id);
        public string UserName => User?.FindFirstValue(AppClaims.UserName);
        public string Email => User?.FindFirstValue(AppClaims.Email);
    }
}
