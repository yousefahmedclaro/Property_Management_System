using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Commands.Companies
{
    public class CompanyDeleteCommand : IRequest
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<CompanyDeleteCommand>
        {
            public async Task Handle(CompanyDeleteCommand request, CancellationToken cancellationToken)
            {
                var company = await context.Companies
                    .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

                if (company is null)
                {
                    throw new NotFoundException();
                }

                var hasProjects = await context.Orders.AnyAsync(c => c.CompanyId == request.Id, cancellationToken);

                if (hasProjects)
                {
                    throw new BadRequestException("You can not remove this company dou to related projects");
                }

                context.Companies.Remove(company);

                await context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
