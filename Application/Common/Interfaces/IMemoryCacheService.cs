using Claro.Application.Common.Enums;

namespace Claro.Application.Common.Interfaces
{
    public interface IMemoryCacheService
    {
        object Get(string key);
        void Add(string key, object content);
        void Remove(string key);
        void Remove(TokenType type, string userId);
    }
}
