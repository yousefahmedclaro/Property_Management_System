using Claro.Application.Common.Enums;
using Identity.Application.Commons.Models;

namespace Identity.Application.Interfaces
{
    public interface ITokenValidatorService
    {
        Task<bool> Verify(TokenType type, string userId, string token);
        Task<TokenObject> Validate(TokenType type, string userId, string token);
    }
}
