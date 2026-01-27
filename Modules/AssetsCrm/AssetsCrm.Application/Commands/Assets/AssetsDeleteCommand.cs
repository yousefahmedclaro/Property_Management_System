using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Commands.Assets
{
    public class AssetsDeleteCommand : IRequest
    {
        public Guid Id { get; set; }


        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<AssetsDeleteCommand>
        {
            public async Task Handle(AssetsDeleteCommand request, CancellationToken cancellationToken)
            {
                var asset = await context.Assets.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

                if (asset is null)
                {
                    throw new NotFoundException();
                }

                //if (asset.val is not null && asset.Values.Any())
                //{
                //    throw new BadRequestException("Asset has values, delete values and try");
                //}

                context.Assets.Remove(asset);

                await context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
