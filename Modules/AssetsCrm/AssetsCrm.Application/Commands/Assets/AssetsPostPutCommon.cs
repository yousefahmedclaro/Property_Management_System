using AssetsCrm.Domain.JsonObjects;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Commands.Assets
{
    public class AssetsPostPutCommon
    {
        public LocalizedStringDto Name { get; set; }

        public LocalizedStringDto Description { get; set; }

        public PointOnMap PointOnMap { get; set; }

        public Guid LocationId { get; set; }

        public Guid ProjectId { get; set; }

        public Guid CompanyId { get; set; }

        public List<string> Images { get; set; }

        public class CommonValidator<T> : AbstractValidator<T> where T : AssetsPostPutCommon
        {
            public CommonValidator(IPropertyCrmDbContext context)
            {
                RuleFor(c => c.Name).LocalizedString(70);

                RuleFor(c => c.Description).LocalizedString(1500);

                RuleFor(c => c.ProjectId).MustAsync(ProjectIsExists)
                    .WithMessage("No project with this id");

                RuleFor(c => c.LocationId).MustAsync(LocationIsExists)
                    .WithMessage("No Location with this id");

                RuleFor(c => c.CompanyId).MustAsync(CompanyIsExists)
                    .WithMessage("No Company with this id");

                Task<bool> ProjectIsExists(Guid id, CancellationToken ct)
                {
                    return context.Orders.AsNoTracking().AnyAsync(c => c.Id == id, ct);
                }
                Task<bool> CompanyIsExists(Guid id, CancellationToken ct)
                {
                    return context.Companies.AsNoTracking().AnyAsync(c => c.Id == id, ct);
                }

                Task<bool> LocationIsExists(Guid id, CancellationToken ct)
                {
                    return context.Locations.AsNoTracking().AnyAsync(c => c.Id == id, ct);
                }
            }
        }
    }
}
