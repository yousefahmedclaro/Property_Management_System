using System.Text;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace PropertyCrm.Application.Commands.Property
{
    public class PropertyPostCommand : PropertyPostPutCommand, IRequest<string>
    {

        public class Validator(IPropertyCrmDbContext context) : CommonValidator<PropertyPostCommand>(context);

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<PropertyPostCommand, string>
        {
            public async Task<string> Handle(PropertyPostCommand request, CancellationToken cancellationToken)
            {
                var durations = await context.RentalDuration
                    .Where(x => request.AllowedRentalDurationIds.Contains(x.Id))
                    .ToListAsync(cancellationToken);

                var property = new PropertyCrm.Domain.Entities.Property
                {
                    OwnerId = request.OwnerId,
                    CategoryId = request.CategoryId,
                    LocationId = request.LocationId,
                    Code = request.Code,
                    Price = request.Price,
                    Size = request.Size,
                    FloorNumber = request.BuildingNumber,
                    AllowedRentalDurations = new List<Domain.Entities.PropertyRentalDuration>()
                };

                foreach (var duration in durations)
                {
                    property.AllowedRentalDurations.Add(new Domain.Entities.PropertyRentalDuration
                    {
                        PropertyId = property.Id,
                        RentalDurationId = duration.Id,
                    });
                }

                context.Property.Add(property);

                await context.SaveChangesAsync(cancellationToken);

                return property.Id.ToString();

            }
        }
    }
}
