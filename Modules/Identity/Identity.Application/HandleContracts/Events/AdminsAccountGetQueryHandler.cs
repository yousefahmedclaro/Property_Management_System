using Claro.Domain;
using Identity.Contract.Models;
using Identity.Contract.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Identity.Application.HandleContracts.Events;

public class AdminsAccountGetQueryHandler(IIdentityDbContext context)
    : IRequestHandler<AdminsAccountGetQuery, List<AdminAccountDto>>
{
    public Task<List<AdminAccountDto>> Handle(AdminsAccountGetQuery request, CancellationToken cancellationToken)
    => context.Users.Where(c => c.Role == Role.Admin).Select(c => new AdminAccountDto
    {
        Id = c.Id,
        Name = c.Name,
        Email = c.Email
    }).ToListAsync(cancellationToken);
}
