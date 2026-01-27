using Claro.Application.Common.Exceptions;
using Claro.Application.Common.Interfaces;
using Identity.Application.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Identity.Application.Queries
{
    public class UserGetQuery : IRequest<UserDto>
    {
        public class Handler(
            IIdentityDbContext context,
            IStorageLocationService storageLocation,
            ICurrentUserService userService)
            : IRequestHandler<UserGetQuery, UserDto>
        {
            public async Task<UserDto> Handle(UserGetQuery request, CancellationToken ct)
            {
                var user = await context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Email == userService.Email, ct);

                if (user is null)
                {
                    throw new NotFoundException();
                }

                return UserDto.Create(user, storageLocation);
            }
        }
    }
}
