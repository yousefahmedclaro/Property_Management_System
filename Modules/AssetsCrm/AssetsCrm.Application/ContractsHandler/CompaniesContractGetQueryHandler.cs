using AssetsCrm.Contract.Models;
using AssetsCrm.Contract.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.ContractsHandler
{
    public class CompaniesContractGetQueryHandler(IPropertyCrmDbContext context)
        : IRequestHandler<CompaniesContractGetQuery, List<CompanyContract>>
    {
        public Task<List<CompanyContract>> Handle(
            CompaniesContractGetQuery request,
            CancellationToken cancellationToken)
            => context.Companies.AsNoTracking()
                .Where(c => request.CompaniesIds.Contains(c.Id))
                .Select(c => new CompanyContract
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToListAsync(cancellationToken);
    }
}
