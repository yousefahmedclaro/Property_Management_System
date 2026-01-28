using AssetsCrm.Application;
using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.Owners;

namespace PropertyCrm.Application.Queries.Owners
{
    public class OwnerGetQuery : IRequest<OwnerVm>
    {
        public Guid Id { get; set; }
        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<OwnerGetQuery, OwnerVm>
        {
            public async Task<OwnerVm> Handle(OwnerGetQuery request, CancellationToken cancellationToken)
            {
                var owner =  await context.Owner
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == request.Id);

                if (owner is null)
                {
                    throw new NotFoundException("owner is null");
                }

                return OwnerVm.Create(owner);
            }
        }
    }
}
