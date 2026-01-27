using AssetsCrm.Application.Models.Companies;
using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Queries.Companies
{
    public class CompanyGetListQuery : IRequest<List<CompanyVm>>
    {
        public class Handler(IPropertyCrmDbContext context)
            : IRequestHandler<CompanyGetListQuery, List<CompanyVm>>
        {
            public Task<List<CompanyVm>> Handle(
                CompanyGetListQuery request,
                CancellationToken cancellationToken)
                => context.Companies
                    .AsNoTracking()
                    .ProjectTo<CompanyVm, Company>()
                    .ToListAsync(cancellationToken);
        }
    }
}
