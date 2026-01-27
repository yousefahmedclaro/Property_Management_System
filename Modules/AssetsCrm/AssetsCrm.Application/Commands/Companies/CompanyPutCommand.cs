using Claro.Application.Common.Enums;
using Claro.Application.Common.Exceptions;
using Claro.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Commands.Companies
{
    public class CompanyPutCommand : CompanyPostPutCommon, IRequest
    {
        public Guid Id { get; set; }

        public class Validator : CommonValidator<CompanyPutCommand> { }

        public class Handler(IPropertyCrmDbContext context, IStorageService service) : IRequestHandler<CompanyPutCommand>
        {
            public async Task Handle(CompanyPutCommand request, CancellationToken cancellationToken)
            {
                var company = await context.Companies.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

                if (company is null)
                {
                    throw new NotFoundException();
                }

                if (request.Logo is not null)
                {
                    var logo = await service.SaveAsync(FileType.Picture.ToString(), request.Logo);

                    company.Logo = logo.saveName;
                }

                company.Name = request.Name.ToLocalizedString();

                company.Mail = request.Mail;

                company.CommercialRegister = request.CommercialRegister;

                company.TaxNumber = request.TaxNumber;

                company.TaxCard = request.TaxCard;

                await context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
