using Claro.Application.Common.Exceptions;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace PropertyCrm.Application.Commands.Contract
{
    public class ContractPutCommand : IRequest<string>
    {
        public Guid Id { get; set; }

        public DateTimeOffset StartData { get; set; }

        public int RentDuaration { get; set; }

        public decimal MonthlyRentAmount { get; set; }

        public int AnnualIncreament { get; set; }

        public decimal Insurance { get; set; }


        public class Validator : AbstractValidator<ContractPutCommand>
        {
            public Validator()
            {
                RuleFor(x => x.Insurance)
                    .NotEmpty()
                    .GreaterThan(0)
                    .WithMessage("insurance must be greater than zero");

                RuleFor(x => x.AnnualIncreament)
                    .NotEmpty()
                    .GreaterThan(0)
                    .WithMessage("Annual Increament must be greater than zero");
            }
        }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<ContractPutCommand, string>
        {
            public async Task<string> Handle(ContractPutCommand request, CancellationToken cancellationToken)
            {
                var contract = await context.Contracts
                    .FirstOrDefaultAsync(x => x.Id == request.Id);

                if (contract is null)
                {
                    throw new NotFoundException("this contract is not found");
                }

                contract.Duration = request.RentDuaration;

                contract.AnnualIncreament = request.AnnualIncreament;

                contract.Insurance = request.Insurance;

                await context.SaveChangesAsync(cancellationToken);

                return contract.Id.ToString();

            }
        }
    }
}
