using Claro.Application.Common.Extensions;
using Claro.Application.Common.Interfaces;
using Claro.Application.Common.Models;
using Claro.Domain;
using Identity.Application.Models;
using Identity.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Identity.Application.Queries
{
    /// <summary>
    /// Get Query for all users type list
    /// </summary>
    public class UsersGetPageQuery : PagingOptionsRequest, IRequest<PaginatedList<UserDto>>
    {
        public Role Role { get; set; }

        public class Validator : PagingOptionsValidator<UsersGetPageQuery> { }

        public class Handler(IIdentityDbContext context, IStorageLocationService storageLocation)
            : IRequestHandler<UsersGetPageQuery, PaginatedList<UserDto>>
        {
            public Task<PaginatedList<UserDto>> Handle(UsersGetPageQuery request, CancellationToken ct) => context.Users
                .AsNoTracking()
                .Where(c => c.Role == request.Role)
                .Search(request,
                    c => c.Name,
                    c => c.PhoneNumber,
                    c => c.Email)
                .OrderByDescending(a => a.CreatedAt)
                .ToPaginatedListAsync(request, ct)
                .ProjectTo<UserDto, User>(storageLocation);
        }
    }
}
