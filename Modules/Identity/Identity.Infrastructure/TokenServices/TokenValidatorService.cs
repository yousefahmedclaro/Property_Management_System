using Claro.Application.Common.Enums;
using Claro.Application.Common.Interfaces;
using Identity.Application.Commons.Models;
using Identity.Application.Interfaces;

namespace Identity.Infrastructure.TokenServices
{
    public class TokenValidatorService(ICacheService cache, IDateTime dateTime) : ITokenValidatorService
    {
        public async Task<bool> Verify(TokenType type, string userId, string token) => await Get(type, userId, token) is not null;

        public Task<TokenObject> Validate(TokenType type, string userId, string token) => Get(type, userId, token);

        private string GetCacheCode(TokenType type, string userId) => $"{type}-{userId}";

        private async Task<TokenObject> Get(TokenType type, string userId, string token)
        {
            var tokenObj = await cache.GetData<TokenObject>(GetCacheCode(type, userId));

            if (tokenObj is null)
            {
                return null;
            }

            if (tokenObj.Token == token)
            {
                return tokenObj;
            }

            tokenObj.NumberOfTries++;

            return null;
        }
    }
}
