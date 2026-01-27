using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Commands.Projects
{
    public class AssetProjectPutCommand : AssetProjectPostPutCommon, IRequest
    {
        public Guid Id { get; set; }

        public class Validator : CommonValidator<AssetProjectPutCommand> { }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<AssetProjectPutCommand>
        {
            public async Task Handle(AssetProjectPutCommand request, CancellationToken cancellationToken)
            {
                var project = await context.Orders.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

                if (project is null)
                {
                    throw new NotFoundException();
                }

                project.Name = request.Name.ToLocalizedString();

                await context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
