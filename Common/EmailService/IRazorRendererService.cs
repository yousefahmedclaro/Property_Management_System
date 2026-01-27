using Claro.Application.Common.Models;

namespace Claro.Application.Common.Interfaces
{
    public interface IRazorRendererService
    {
        Task<string> RenderAsync<TModel>(string viewName, TModel model) where TModel : EmailTemplate;
    }
}
