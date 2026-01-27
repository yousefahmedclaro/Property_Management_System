using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AssetsCrm.Application.Models.Companies;
using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Exceptions;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Queries.Companies
{
    public class CompaniesGetQuery : IRequest<CompanyDto>
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context, IStorageLocationService locationService)
            : IRequestHandler<CompaniesGetQuery, CompanyDto>
        {
            public async Task<CompanyDto> Handle(CompaniesGetQuery request, CancellationToken cancellationToken)
            {
                var company = await context.Companies
                    .AsNoTracking()
                    .Include(c => c.Projects)
                    .ThenInclude(c => c.Assets)
                    .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

                if (company is null)
                {
                    throw new NotFoundException();
                }

                return CompanyDto.Create(company, locationService);
            }
        }
    }
}
