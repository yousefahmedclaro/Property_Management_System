using AssetsCrm.Domain.Entities;
using AssetsCrm.Domain.Enums;
using AssetsCrm.Domain.JsonObjects;
using AssetsCrm.Domain.JsonObjects;
using FluentValidation;
using MassTransit.Transports;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Commands.Projects
{
    public class AssetProjectPostCommand : AssetProjectPostPutCommon, IRequest<string>
    {
        public Guid CompanyId { get; set; }
        public string Requirements { get; set; }
        public string OrderCode { get; set; }


        public class Validator : CommonValidator<AssetProjectPostCommand>
        {
            public Validator(IPropertyCrmDbContext context)
            {
                RuleFor(c => c.CompanyId)
                    .MustAsync(CompanyIsExists)
                    .WithMessage("No company with this id.");

                Task<bool> CompanyIsExists(Guid id, CancellationToken ct)
                {
                    return context.Companies.AnyAsync(c => c.Id == id, ct);
                }
                RuleFor(c => c.Requirements)
                    .NotEmpty()
                    .MaximumLength(2000);


            }
        }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<AssetProjectPostCommand, string>
        {
            public async Task<string> Handle(AssetProjectPostCommand request, CancellationToken cancellationToken)
            {
                var project = new AssetProject
                {
                    Name      = request.Name.ToLocalizedString(),
                    CompanyId = request.CompanyId,
                    Requirements = request.Requirements,
                    OrderCode = request.OrderCode,
                    Status = new List<OrderStatus>
                    {
                        new OrderStatus
                        {
                           Id = Guid.NewGuid(),
                           Status = Status.NewOrder,
                           Date = DateTime.UtcNow
                        }


                    }

                };

                await context.Orders.AddAsync(project, cancellationToken);

                await context.SaveChangesAsync(cancellationToken);

                return project.Id.ToString();
            }
        }
    }
}

