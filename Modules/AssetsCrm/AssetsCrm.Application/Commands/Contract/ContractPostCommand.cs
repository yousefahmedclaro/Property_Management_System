using PropertyCrm.Domain.Entities;
using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using FluentValidation;

namespace PropertyCrm.Application.Commands.Contract
{
    public class ContractPostCommand : IRequest<string>
    {
        public Guid OwnerId { get; set; }

        public Guid RenterId { get; set; }


        public Guid PropertyId { get; set; }

        public DateTimeOffset StartData { get; set; }

        public Guid RentalDurationId { get; set; }

        public decimal MonthlyRentAmount { get; set; }

        public int AnnualIncreament { get; set; }

        public decimal Insurance { get; set; }


        public class Validator : AbstractValidator<ContractPostCommand>
        {
            public Validator()
            {
                RuleFor(x => x.OwnerId)
                    .NotEmpty()
                    .WithMessage("OwnerId is required");

                RuleFor(x => x.RenterId)
                    .NotEmpty()
                    .WithMessage("RenterId is required");

                RuleFor(x => x.PropertyId)
                    .NotEmpty()
                    .WithMessage("PropertyId is required");

                RuleFor(x => x.RentalDurationId)
                    .NotEmpty()
                    .WithMessage("RentalDurationId is required");

                RuleFor(x => x.MonthlyRentAmount)
                    .NotEmpty()
                    .WithMessage("MonthlyRentAmount can not be null")
                    .GreaterThan(0)
                    .WithMessage("MonthlyRentAmount must be greater than zero");

                RuleFor(x => x.Insurance)
                    .NotEmpty()
                    .WithMessage("Insurance must be greater than zero");

                RuleFor(x => x.AnnualIncreament)
                    .NotEmpty()
                    .WithMessage("Annual Increament can not be null");

            }
        }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<ContractPostCommand, string>
        {
            public async Task<string> Handle(ContractPostCommand request, CancellationToken cancellationToken)
            {

                var property = await context.Property
                    .FirstOrDefaultAsync(x=> x.Id == request.PropertyId, cancellationToken);

                if (property is null)
                {
                    throw new NotFoundException("property not found");
                }


                var renter = await context.Renter
                    .FirstOrDefaultAsync(x=> x.Id == request.RenterId, cancellationToken);

                if (renter is null)
                {
                    throw new NotFoundException("renter not found");
                }


                var owner =  await context.Owner
                    .FirstOrDefaultAsync(x=> x.Id == request.OwnerId, cancellationToken);

                if (owner is null)
                {
                    throw new NotFoundException("owner not found");
                }

                var selectedRentalDuration = await context.RentalDuration
                    .FirstOrDefaultAsync(x => x.Id == request.RentalDurationId, cancellationToken);

                if (selectedRentalDuration is null)
                {
                    throw new NotFoundException("Rental Duration not found");
                }


                var isDurationAllowed = await context.PropertyRentalDuration
                    .AnyAsync(x => x.PropertyId == request.PropertyId
                    && x.RentalDurationId == request.RentalDurationId, cancellationToken);

                if (! isDurationAllowed)
                {
                    throw new NotFoundException("This rental duration is not allowed for this property");
                }

                if (property.IsAvailable)
                {
                    var contract = new Contracts()
                    {
                        OwnerId = request.OwnerId,
                        RenterId = request.RenterId,
                        PropertyId = request.PropertyId,
                        StartDate = request.StartData,
                        ContractSignDate = DateTime.UtcNow,
                        RentalDurationId = request.RentalDurationId,
                        Insurance = request.Insurance,
                        AnnualIncreament = request.AnnualIncreament,
                    };

                    property.IsAvailable = false;

                    contract.ContractCost = selectedRentalDuration.Months * request.MonthlyRentAmount;

                    owner.Budget += contract.ContractCost;

                    renter.Budget -= contract.ContractCost;

                    context.Contracts.Add(contract);

                    await context.SaveChangesAsync(cancellationToken);

                    return contract.Id.ToString();
                }
                return null;
            }
        }
    }
}
