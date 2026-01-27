using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Enums;
using Claro.Application.Common.Interfaces;
using FluentValidation;
using MediatR;

namespace AssetsCrm.Application.Commands.Companies
{
    public class CompanyPostCommand : CompanyPostPutCommon, IRequest<string>
    {
        public class Validator : CommonValidator<CompanyPostCommand>
        {
            public Validator() => RuleFor(c => c.Logo).NotNull();
        }

        public class Handler(IPropertyCrmDbContext context, IStorageService service)
            : IRequestHandler<CompanyPostCommand, string>
        {
            public async Task<string> Handle(CompanyPostCommand request, CancellationToken cancellationToken)
            {
                var company = new Company
                {
                    Name = request.Name.ToLocalizedString(),
                    Mail = request.Mail,
                    CommercialRegister = request.CommercialRegister,
                    TaxNumber = request.TaxNumber,
                    TaxCard = request.TaxCard,
                    PhoneNumber = request.phoneNumber
                };

                var logo = await service.SaveAsync(FileType.Picture.ToString(), request.Logo);

                company.Logo = logo.saveName;

                await context.Companies.AddAsync(company, cancellationToken);

                await context.SaveChangesAsync(cancellationToken);

                return company.Id.ToString();
            }
        }
    }
}
