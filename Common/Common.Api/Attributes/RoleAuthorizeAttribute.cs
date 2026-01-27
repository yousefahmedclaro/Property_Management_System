using Claro.Domain;
using Microsoft.AspNetCore.Authorization;

namespace Common.Api.Attributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class RoleAuthorizeAttribute : AuthorizeAttribute
    {
        public RoleAuthorizeAttribute(params Role[] roles) => Roles = string.Join(",", roles.Select(role => Enum.GetName(role.GetType(), role)));
    }
}
