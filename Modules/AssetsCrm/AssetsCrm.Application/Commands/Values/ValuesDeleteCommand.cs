using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Commands.Values
{
    public class ValuesDeleteCommand : IRequest
    {
        public Guid studyId { get; set; }
        public Guid ValueId { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<ValuesDeleteCommand>
        {
            public async Task Handle(ValuesDeleteCommand request, CancellationToken cancellationToken)
            {
                var study = await context.Studies.FirstOrDefaultAsync(c => c.Id == request.studyId, cancellationToken);

                if (study is null)
                {
                    throw new NotFoundException();
                }

                study.Values?.RemoveAll(c => c.Id == request.ValueId);

                await context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
