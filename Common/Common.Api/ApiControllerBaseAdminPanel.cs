using Microsoft.AspNetCore.Mvc;

namespace Common.Api
{
    [ApiExplorerSettings(GroupName = "AdminPanel")]
    [Area("AdminPanel")]
    public abstract class ApiControllerBaseAdminPanel : ApiBase { }
}
