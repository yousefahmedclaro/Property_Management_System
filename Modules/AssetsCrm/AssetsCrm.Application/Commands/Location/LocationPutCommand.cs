using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace PropertyCrm.Application.Commands.Location
{
    public class LocationPutCommand : LocationPostPutCommand, IRequest<string>
    {
        public Guid Id { get; set; }

        public class Validator(IPropertyCrmDbContext context) : CommonValidator<LocationPutCommand>(context);

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<LocationPutCommand, string>
        {
            public async Task<string> Handle(LocationPutCommand request, CancellationToken cancellationToken)
            {
                var location = await context.Location
                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (location is null)
                {
                    throw new NotFoundException("Location not found");
                }

                location.Name = request.Name.ToLocalizedString();

                await context.SaveChangesAsync(cancellationToken);

                return location.Id.ToString();
            }
        }
    }
}
