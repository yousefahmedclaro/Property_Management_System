using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Application.Commands.Location
{
    public class LocationPostCommand : LocationPostPutCommand, IRequest<string>
    {
        public class Validator(IPropertyCrmDbContext context) : CommonValidator<LocationPostCommand>(context);

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<LocationPostCommand, string>
        {
            public async Task<string> Handle(LocationPostCommand request, CancellationToken cancellationToken)
            {
                var location = new PropertyCrm.Domain.Entities.Location
                {
                    Name = request.Name.ToLocalizedString(),
                };

                context.Location.Add(location);

                await context.SaveChangesAsync(cancellationToken);

                return location.Id.ToString();
            }
        }
    }
}
