using System;
using System.Collections.Generic;
using System.Text;
using AssetsCrm.Application;
using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace PropertyCrm.Application.Commands.Owners
{
    public class OwnerDeleteCommand : IRequest<string>
    {
        public Guid Id { get; set; }
        public class Handle(IPropertyCrmDbContext context) : IRequestHandler<OwnerDeleteCommand, string>
        {
            async Task<string> IRequestHandler<OwnerDeleteCommand, string>.Handle(OwnerDeleteCommand request, CancellationToken cancellationToken)
            {
                var owner = await context.Owner.FirstOrDefaultAsync(x => x.Id == request.Id);

                if (owner is null)
                {
                    throw new NotFoundException("this owner not exist");
                }

                context.VRemove(owner);

                await context.SaveChangesAsync(cancellationToken);

                return owner.Id.ToString();
            }
        }
    }
}
