using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.Property;

namespace PropertyCrm.Application.Queries.Property
{
    public class PropertyGetQuery : IRequest<PropertyVm>
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<PropertyGetQuery, PropertyVm>
        {
            public async Task<PropertyVm> Handle(PropertyGetQuery request, CancellationToken cancellationToken)
            {
                var property = await context.Property
                    .Include(x => x.Owner)
                    .Include(x => x.Location)
                    .Include(x => x.Category)
                    .Include(x => x.AllowedRentalDurations)
                    .ThenInclude(x => x.RentalDuration)
                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (property is null)
                {
                    throw new NotFoundException("this property is not found");
                }

                return PropertyVm.Create(property);
            }
        }
    }
}
