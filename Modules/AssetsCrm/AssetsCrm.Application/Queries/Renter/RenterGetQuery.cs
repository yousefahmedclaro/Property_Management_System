using AssetsCrm.Application;
using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.Renter;

namespace PropertyCrm.Application.Queries.Renter
{
    public class RenterGetQuery : IRequest<RenterVm>
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<RenterGetQuery, RenterVm>
        {
            public async Task<RenterVm> Handle(RenterGetQuery request, CancellationToken cancellationToken)
            {
                var renter = await context.Renter
                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (renter is null)
                {
                    throw new NotFoundException("renter is not found");
                }
                return RenterVm.Create(renter);
            }
        }
    }
}
