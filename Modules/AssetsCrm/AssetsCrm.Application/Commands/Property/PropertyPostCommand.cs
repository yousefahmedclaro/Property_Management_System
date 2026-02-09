using System.Text;
using MediatR;

namespace PropertyCrm.Application.Commands.Property
{
    public class PropertyPostCommand : PropertyPostPutCommand, IRequest<string>
    {

        public class Validator(IPropertyCrmDbContext context) : CommonValidator<PropertyPostCommand>(context);

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<PropertyPostCommand, string>
        {
            public async Task<string> Handle(PropertyPostCommand request, CancellationToken cancellationToken)
            {
                var property = new PropertyCrm.Domain.Entities.Property
                {
                    OwnerId = request.OwnerId,
                    CategoryId = request.CategoryId,
                    LocationId = request.LocationId,
                    Code = request.Code,
                    Price = request.Price,
                    Size = request.Size,
                    FloorNumber = request.BuildingNumber,
                };


                context.Property.Add(property);

                await context.SaveChangesAsync(cancellationToken);

                return property.Id.ToString();

            }
        }
    }
}
