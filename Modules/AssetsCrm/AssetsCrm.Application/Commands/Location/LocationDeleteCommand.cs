using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace PropertyCrm.Application.Commands.Location
{
    public class LocationDeleteCommand : IRequest<string>
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<LocationDeleteCommand, string>
        {
            public async Task<string> Handle(LocationDeleteCommand request, CancellationToken cancellationToken)
            {
                var location = await context.Location
                    .Include(l => l.Properities)
                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (location is null)
                {
                    throw new NotFoundException("Location not found");
                }

                if (location.Properities?.Any() == true)
                {
                    throw new ValidationException();
                }

                context.VRemove(location);

                await context.SaveChangesAsync(cancellationToken);

                return location.Id.ToString();
            }
        }
    }
}
