using AssetsCrm.Domain.JsonObjects;
using Claro.Application.Common.Enums;
using Claro.Application.Common.Exceptions;
using Claro.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Commands.Values
{
    public class ValuesPostCommand : ValuesPostPutCommon, IRequest<string>
    {
        public class Validator(IPropertyCrmDbContext context) : CommonValidator<ValuesPostCommand>(context);

        public class Handler(IPropertyCrmDbContext context, IStorageService storageService)
            : IRequestHandler<ValuesPostCommand, string>
        {
            public async Task<string> Handle(ValuesPostCommand request, CancellationToken cancellationToken)
            {
                var study = await context.Studies.FirstOrDefaultAsync(c => c.Id == request.studyId, cancellationToken);

                if (study is null)
                {
                    throw new NotFoundException();
                }

                study.Values ??= new List<Value>();

                var value = new Value
                {
                    Id          = Guid.NewGuid(),
                    Price       = request.Value,
                    EvaluatedAt = DateTimeOffset.Now,
                    EvaluatedBy = "Claro",
                    IsCurrent   = false,
                    IsFinal     = request.IsFinal,
                    Detailed    = request.Detailed,
                    IsRental    = request.IsRental
                };

                if (request.Report is not null)
                {
                    var report = await storageService.SaveAsync(FileType.Document.ToString(), request.Report);

                    value.Report = report.saveName;
                }

                study.Values.Add(value);

                await context.SaveChangesAsync(cancellationToken);

                return value.Id.ToString();
            }
        }
    }
}
