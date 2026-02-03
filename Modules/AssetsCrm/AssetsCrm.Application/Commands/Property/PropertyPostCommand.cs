using MediatR;
using System.Text;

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
                    Code = GeneratePropertyCode(request.Location, request.Category.ToString()),
                    Price = request.Price,
                    Size = request.Size,
                    Category = request.Category,
                    stringLocation = request.Location,
                    FloorNumber = request.FloorNumber,
                };

                context.Property.Add(property);

                await context.SaveChangesAsync(cancellationToken);

                return property.Id.ToString();

            }
            private static string GeneratePropertyCode(string location, string category)
            {
                StringBuilder PropertyCode = new StringBuilder();

                Random random = new Random();

                int randomNumber = random.Next(1, 9999);

                PropertyCode.Append($"#{randomNumber}-{category}-in-{location}");

                return PropertyCode.ToString();
            }
        }
    }
}
