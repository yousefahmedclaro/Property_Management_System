using AssetsCrm.Application.Models.Studies;
using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Queries.Studies
{
    public class StudyGetLookUpListQuery : IRequest<List<StudyShortVm>>
    {
        public class Handler(IPropertyCrmDbContext context, ICurrentUserService userService) : IRequestHandler<StudyGetLookUpListQuery, List<StudyShortVm>>
        {
            public async Task<List<StudyShortVm>> Handle(StudyGetLookUpListQuery request, CancellationToken cancellationToken)
            {
                return await context.Studies
                    .AsNoTracking()
                    .WhereIf(!userService.IsAdmin)
                    .ProjectTo<StudyShortVm, Study>()
                    .ToListAsync();
            }
        }
    }
}
