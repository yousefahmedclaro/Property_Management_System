using AssetsCrm.Application.Models.Studies;
using Claro.Application.Common.Exceptions;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Queries.Studies
{
    public class StudiesGetQuery : IRequest<StudyDTO>
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<StudiesGetQuery, StudyDTO>
        {
            public async Task<StudyDTO> Handle(StudiesGetQuery request, CancellationToken cancellationToken)
            {
                var study = await context.Studies
                    .Include(x => x.Asset)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

                if (study is null)
                {
                    throw new NotFoundException();
                }

                return StudyDTO.MapToStudyDTO(study);
            }
        }
    }
}
