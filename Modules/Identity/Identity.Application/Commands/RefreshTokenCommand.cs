using Claro.Application.Common.Exceptions;
using Identity.Application.Commons.Models;
using Identity.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Identity.Application.Commands
{
    public class RefreshTokenCommand : IRequest<AuthResponse>
    {
        public string RefreshToken { get; set; }

        public class Handler(
            IIdentityDbContext context,
            ITokenService tokenService)
            : IRequestHandler<RefreshTokenCommand, AuthResponse>
        {
            public async Task<AuthResponse> Handle(RefreshTokenCommand request, CancellationToken ct)
            {
                var session = await context.Sessions.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.RefreshToken == request.RefreshToken, ct);

                if (session is null)
                {
                    throw new ForbiddenAccessException();
                }

                var user = await context.Users.FindAsync(session.UserId, ct);

                return await tokenService.GenerateAuthJwtToken(user, ct);
            }
        }
    }
}
