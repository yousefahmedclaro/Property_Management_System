using Claro.Application.Common.Extensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.RentalDurations;
using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Application.Queries.RentalDurations
{
    public class PropertyRentalDurationGetQuery : IRequest<List<RentalDurationShortVm>>
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context) :
            IRequestHandler<PropertyRentalDurationGetQuery, List<RentalDurationShortVm>>
        {
            public async Task<List<RentalDurationShortVm>> Handle(PropertyRentalDurationGetQuery request, CancellationToken cancellationToken)
            {
                return await context.PropertyRentalDuration
                    .Where(x => x.PropertyId == request.Id)
                    .Select(x => RentalDurationShortVm.Create(x.RentalDuration))
                    .ToListAsync(cancellationToken);
            }
        }
    }
}
