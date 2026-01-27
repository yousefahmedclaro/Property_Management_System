using Asp.Versioning;
using Common.Api;
using Identity.Application.Interfaces;

namespace API.Controllers
{
    /// <summary>
    /// This for test any function you need
    /// </summary>
    [ApiVersion(1)]
    public class TestController(IIdentityManager identityManager) : ApiControllerBaseAdminPanel
    {
        //[HttpGet]
        //public Task AddUser()
        //{
        //    return DependencyInjection.CreateDefaultUser(identityManager);
        //}
    }
}
