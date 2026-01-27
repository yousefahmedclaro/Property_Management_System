using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Commands.Studies
{
    public class StudiesDeleteCommand : IRequest
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<StudiesDeleteCommand>
        {
            public async Task Handle(StudiesDeleteCommand request, CancellationToken cancellationToken)
            {
                var study = await context.Studies
                    .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

                if (study is null)
                {
                    throw new NotFoundException();
                }

                context.VRemove(study);

                await context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
