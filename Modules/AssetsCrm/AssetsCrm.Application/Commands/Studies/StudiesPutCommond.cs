using AssetsCrm.Domain.Enums;
using AssetsCrm.Domain.JsonObjects;
using Claro.Application.Common.Exceptions;
using Claro.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace AssetsCrm.Application.Commands.Studies
{
    public class StudiesPutCommand : StudiesPostPutCommon, IRequest
    {
        public Guid Id { get; set; }

        public class Validator() : CommonValidator<StudiesPutCommand>;

        public class Handler(IPropertyCrmDbContext context, IStorageService storageService) : IRequestHandler<StudiesPutCommand>
        {
            public async Task Handle(StudiesPutCommand request, CancellationToken cancellationToken)
            {
                var study = await context.Studies
                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (study is null)
                {
                    throw new NotFoundException();
                }

                study.Name = request.Name.ToLocalizedString();

                study.RentalValue = request.RentalValue;

                study.MarketValue = request.Value;



                study.Status.Add(new()
                {
                    Status = StudyStatus.Updated,
                    Date   = DateTimeOffset.Now
                });

                //study.Tags.Add(new()
                //{
                //    Name = 
                //    Category = Category.Study
                //});





                if (request.FinalReport is not null)
                {
                    var file = await storageService.SaveAsync("StudiesFiles",request.FinalReport);

                    study.FinalReport = file.saveName;
                }

                await context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
