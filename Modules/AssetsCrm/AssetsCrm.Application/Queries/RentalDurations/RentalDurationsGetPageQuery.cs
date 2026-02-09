using System;
using System.Collections.Generic;
using System.Text;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.RentalDurations;
using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Application.Queries.RentalDurations
{
    public class RentalDurationsGetPageQuery : PagingOptionsRequest, IRequest<PaginatedList<RentalDurationVm>>
    {
        public class Handler(IPropertyCrmDbContext context)
            : IRequestHandler<RentalDurationsGetPageQuery, PaginatedList<RentalDurationVm>>
        {
            public async Task<PaginatedList<RentalDurationVm>> Handle(RentalDurationsGetPageQuery request, CancellationToken ct)
                => await context.RentalDuration
                    .AsNoTracking()
                    .ToPaginatedListAsync(request, ct)
                    .ProjectTo<RentalDurationVm, RentalDuration>();
        }
    }
}
