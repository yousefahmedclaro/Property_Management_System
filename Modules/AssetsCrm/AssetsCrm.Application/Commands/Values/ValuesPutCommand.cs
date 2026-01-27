using AssetsCrm.Domain.JsonObjects;
using Claro.Application.Common.Enums;
using Claro.Application.Common.Exceptions;
using Claro.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Commands.Values
{
    public class ValuesPutCommand : ValuesPostPutCommon, IRequest
    {
        public Guid ValueId { get; set; }

        public class Validator(IPropertyCrmDbContext context) : CommonValidator<ValuesPutCommand>(context);

        public class Handler(IPropertyCrmDbContext context, IStorageService storageService)
            : IRequestHandler<ValuesPutCommand>
        {
            public async Task Handle(ValuesPutCommand request, CancellationToken cancellationToken)
            {
                var study = await context.Studies.FirstOrDefaultAsync(c => c.Id == request.studyId, cancellationToken);

                if (study is null)
                {
                    throw new NotFoundException();
                }

                var val = study.Values.FirstOrDefault(c => c.Id == request.ValueId);

                if (val is null)
                {
                    throw new NotFoundException();
                }

                //if (val.IsCurrent) throw new BadRequestException("You can not update Current value please add new one");

                study.Values.Remove(val);

                var value = new Value
                {
                    Id          = Guid.NewGuid(),
                    Price       = request.Value,
                    EvaluatedAt = DateTimeOffset.Now,
                    EvaluatedBy = "Claro",
                    IsCurrent   = false,
                    IsFinal     = request.IsFinal,
                    Detailed    = request.Detailed,
                    IsRental    = request.IsRental,
                    Report      = val.Report
                };

                if (request.Report is not null)
                {
                    var report = await storageService.SaveAsync(FileType.Document.ToString(), request.Report);

                    value.Report = report.saveName;
                }

                study.Values.Add(value);

                await context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
