using Claro.Application.Common.Enums;
using Claro.Application.Common.Exceptions;
using Claro.Application.Common.Interfaces;
using Identity.Application.Commons.Models;
using Identity.Application.Interfaces;
using Identity.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using IdentityOptions = Claro.Infrastructure.Models.IdentityOptions;

namespace Identity.Infrastructure.TokenServices
{
    public class TokenGeneratorService(
        UserManager<User> userManager,
        ICacheService cache,
        IDateTime dateTime,
        IOptions<IdentityOptions> userIdentityOptions)
        : ITokenGeneratorService
    {
        private readonly IdentityOptions _identityOptions = userIdentityOptions.Value;

        public async Task<string> GenerateEmailConfirmationTokenAsync(User user)
        {
            var longToken = await userManager.GenerateEmailConfirmationTokenAsync(user);

            if (!_identityOptions.NumericVerificationToken)
            {
                return longToken;
            }

            var key = GenerateToken();

            await AddToCache(TokenType.ConfirmEmail, user.Id, key, longToken);

            return key;
        }

        public async Task<string> GenerateChangeEmailTokenAsync(User user, string newEmail)
        {
            var longToken = await userManager.GenerateChangeEmailTokenAsync(user, newEmail);

            if (!_identityOptions.NumericVerificationToken)
            {
                return longToken;
            }

            var key = GenerateToken();

            await AddToCache(TokenType.ChangeEmail, user.Id, key, longToken, newEmail);

            return key;
        }

        public async Task<string> GeneratePasswordResetTokenAsync(User user)
        {
            var longToken = await userManager.GeneratePasswordResetTokenAsync(user);

            if (!_identityOptions.NumericVerificationToken)
            {
                return longToken; //ToDO chick if work with phone number and other
            }

            var key = GenerateToken();

            await AddToCache(TokenType.ResetPassword, user.Id, key, longToken);

            return key;
        }

        public async Task<string> GeneratePhoneNumberConfirmationTokenAsync(User user)
        {
            var key = GenerateToken();

            await AddToCache(TokenType.ConfirmPhoneNumber, user.Id, key, null);

            return key;
        }

        public async Task<string> GenerateChangePhoneNumberTokenAsync(User user, string phoneNumber)
        {
            var longToken = await userManager.GenerateChangePhoneNumberTokenAsync(user, phoneNumber);

            var key = GenerateToken();

            await AddToCache(TokenType.ChangePhoneNumber, user.Id, key, longToken, phoneNumber);

            return key;
        }

        private async Task AddToCache(
            TokenType type,
            Guid userId,
            string token,
            string longToken,
            object extraData = null)
        {
            var code = $"{type}-{userId}";

            var old = await cache.GetData<TokenObject>(code);

            if (old is not null)
            {
                throw new BadRequestException("It is too soon for new token");
            }

            var tokenObject = new TokenObject
            {
                UserId    = userId,
                Type      = type,
                Token     = token,
                LongToken = longToken,
                ExpiresAt = dateTime.Now.AddMinutes(_identityOptions.TokenExpirationPeriod),
                ExtraData = extraData
            };

            await cache.SetData(code,
                tokenObject,
                DateTimeOffset.Now.AddMinutes(5)); //ToDo change time from app setting
        }

        private string GenerateToken() => Guid.NewGuid().ToString("N").ToUpper()[..(_identityOptions.NumericTokenLength / 2)]
            .ToCharArray()
            .Aggregate(string.Empty, (current, next) => current + (int) next);
    }
}
