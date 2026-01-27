using Claro.Application.Common.Extensions;
using Claro.Domain;
using Hangfire.Dashboard;
using Identity.Infrastructure.Models;

namespace API.Filters
{
    public class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
    {
        public bool Authorize(DashboardContext context) => context.GetHttpContext()?.User.Roles<Role>(AppClaims.Roles).HasAny(Role.Admin) ?? false;
    }
}
