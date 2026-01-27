using Identity.Application.Commons.Models;
using Identity.Domain.Entities;

namespace Identity.Application.Interfaces
{
    public interface ITokenService
    {
        /// <summary>
        /// Generates jwt token for an authenticated user.
        /// </summary>
        Task<AuthResponse> GenerateAuthJwtToken(User user, CancellationToken ct);
    }
}
