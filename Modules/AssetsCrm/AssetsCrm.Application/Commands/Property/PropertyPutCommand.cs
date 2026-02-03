using PropertyCrm.Application;
using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace PropertyCrm.Application.Commands.Property
{
    public class PropertyPutCommand : PropertyPostPutCommand, IRequest<string>
    {
        public Guid Id { get; set; }

        public class Validator(IPropertyCrmDbContext context) : CommonValidator<PropertyPutCommand>(context);

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<PropertyPutCommand, string>
        {
            public async Task<string> Handle(PropertyPutCommand request, CancellationToken cancellationToken)
            {
                var property = await context.Property.FirstOrDefaultAsync(x => x.Id == request.Id);

                if (property is null)
                {
                    throw new NotFoundException($"Property with Id {request.Id} not found.");
                }

                property.Category = request.Category;

                property.Price = request.Price;

                property.Size = request.Size;

                property.stringLocation = request.Location;

                property.FloorNumber = request.FloorNumber;

                await context.SaveChangesAsync(cancellationToken);

                return property.Id.ToString();
            }
        }
    }
}
