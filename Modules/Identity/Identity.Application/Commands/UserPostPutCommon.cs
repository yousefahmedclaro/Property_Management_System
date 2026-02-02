using PropertyCrm.Contract.Queries;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Interfaces;
using FluentValidation;
using Identity.Application.Commons.Models;
using Identity.Domain.JasonObjects;

namespace Identity.Application.Commands
{
    public class UserPostPutCommon
    {
        public string PhoneNumber { get; set; }

        public FullNameDto FullName { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public string ConfirmPassword { get; set; }

        //public List<Guid> CompaniesIds { get; set; }

        //public async Task<List<Company>> GetUserCompany(IClaroSender sender)
        //{
        //    var companies = await sender.Send(new CompaniesContractGetQuery
        //    { CompaniesIds = CompaniesIds });

        //    return companies.Select(c => new Company
        //    {
        //        Id = c.Id,
        //        Name = c.Name
        //    }).ToList();
        //}

        public class UserPostCommonValidator<T> : AbstractValidator<T> where T : UserPostPutCommon
        {
            public UserPostCommonValidator()
            {
                RuleFor(c => c.FullName.FirstName).NotEmpty().MinimumLength(2);

                RuleFor(c => c.FullName.LastName).NotEmpty().MinimumLength(2);

                RuleFor(c => c.PhoneNumber).NotEmpty().PhoneNumber();

                RuleFor(c => c.Email).NotEmpty().EmailAddress();
            }
        }
    }
}
