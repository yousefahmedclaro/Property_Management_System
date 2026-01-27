using AssetsCrm.Domain.Entities;
using AssetsCrm.Domain.Enums;
using AssetsCrm.Domain.JsonObjects;
using Claro.Application.Common.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Commands.Studies
{
    public class StudiesPostCommand : StudiesPostPutCommon, IRequest<string>
    {
        public Guid AssetId { get; set; }

        public class Validator : CommonValidator<StudiesPostCommand>
        {
            public Validator(IPropertyCrmDbContext context)
            {
                RuleFor(c => c.AssetId).MustAsync(AssetIsExists)
                    .WithMessage("No Asset with this id");

                Task<bool> AssetIsExists(Guid id, CancellationToken ct)
                {
                    return context.Assets.AsNoTracking().AnyAsync(c => c.Id == id, ct);
                }
            }
        }

        public class Handler(IPropertyCrmDbContext context, IStorageService storageService) : IRequestHandler<StudiesPostCommand, string>
        {
            public async Task<string> Handle(StudiesPostCommand request, CancellationToken ct)
            {
                var study = new Study
                {
                    Name        = request.Name.ToLocalizedString(),
                    AssetId     = request.AssetId,
                    MarketValue = request.Value,
                    RentalValue = request.RentalValue,
                    Tags        = new List<JsonTag>(),
                    Status = 
                    [
                        new()
                        {
                            Status = StudyStatus.New,
                            Date   = DateTimeOffset.Now
                        }
                    ]
                };

                study.Tags.AddRange(request.Tags.Select(c => new JsonTag
                {
                    Id = c.Id,
                    Name = c.Name.ToLocalizedString(),
                    Category = Category.Study
                }).ToList());

                if (request.FinalReport is not null)
                {
                    var file = await storageService.SaveAsync("StudiesFiles",request.FinalReport);
                    study.FinalReport = file.saveName;
                }

                await context.Studies.AddAsync(study, ct);

                await context.SaveChangesAsync(ct);

                return study.Id.ToString();
            }
        }
    }
}
