using PropertyCrm.Application;
using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace PropertyCrm.Application.Commands.Property
{
    public class PropertyDeleteCommand : IRequest<string>
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<PropertyDeleteCommand, string>
        {
            public async Task<string> Handle(PropertyDeleteCommand request, CancellationToken cancellationToken)
            {
                var property = await context.Property.FirstOrDefaultAsync(x => x.Id == request.Id);

                if (property is null)
                {
                    throw new NotFoundException($"Property with Id {request.Id} not found.");
                }

                context.VRemove(property);

                await context.SaveChangesAsync(cancellationToken);

                return request.Id.ToString();
            }
        }
    }
}
