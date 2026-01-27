using AssetsCrm.Application.Models.Studies;
using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Interfaces;
using Claro.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Queries.Studies
{
    public class StudiesGetPageQuery : PagingOptionsRequest, IRequest<PaginatedList<StudyDTO>>
    {
        public class Handler(IPropertyCrmDbContext context, ICurrentUserService currentUser)
            : IRequestHandler<StudiesGetPageQuery, PaginatedList<StudyDTO>>
        {
            public async Task<PaginatedList<StudyDTO>> Handle(StudiesGetPageQuery request, CancellationToken ct)
            {
                return await context.Studies
                    .AsNoTracking()
                    .Include(s => s.Asset)
                    .WhereIf(!currentUser.IsAdmin)
                    .ToPaginatedListAsync(request, ct)
                    .ProjectTo<StudyDTO, Study>();
            }
        }
    }
}
