using Claro.Application.Common;
using Claro.Application.Common.Exceptions;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Interfaces;
using Claro.Domain;
using FluentValidation;
using Identity.Application.Interfaces;
using Identity.Application.Resources.Accounts;
using Identity.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Identity.Application.Commands
{
    /// <summary>
    /// Add User from Dashboard
    /// </summary>
    public class UserPostCommand : UserPostPutCommon, IRequest<string>
    {
        public Role Role { get; set; }

        public class Validator : UserPostCommonValidator<UserPostCommand>
        {
            public Validator(IIdentityDbContext context)
            {
                RuleFor(c => c.PhoneNumber).MustAsync(PhoneIsUnique).WithMessage(AccountsRes.PhoneNumber);

                RuleFor(c => c.Email).MustAsync(EmailIsUnique).WithMessage(AccountsRes.ExistingEmail);

                RuleFor(c => c.Role).IsInEnum();

                RuleFor(c => c.Password)
                    .NotEmpty()
                    .Length(Constants.MinPassword, Constants.MaxPassword)
                    .WithMessage(string.Format(AccountsRes.Password,
                        Constants.MinPassword,
                        Constants.MaxPassword));

                RuleFor(c => c.ConfirmPassword)
                    .Must((m, confirm) => m.Password == confirm)
                    .WithMessage(string.Format(AccountsRes.ConfirmPassword));

                Task<bool> PhoneIsUnique(string phone, CancellationToken ct)
                {
                    return context.Users.AllAsync(c => c.PhoneNumber != phone, ct);
                }

                Task<bool> EmailIsUnique(string email, CancellationToken ct)
                {
                    return context.Users.AllAsync(c => c.Email != email, ct);
                }
            }
        }

        public class Handler(IIdentityManager identityManager, IClaroSender sender, IDateTime dateTime)
            : IRequestHandler<UserPostCommand, string>
        {
            public async Task<string> Handle(UserPostCommand request, CancellationToken ct)
            {
                var user = new User
                {
                    Name           = request.FullName.ToFullName(),
                    UserName       = request.Email.GenerateUsername(),
                    Email          = request.Email,
                    PhoneNumber    = request.PhoneNumber,
                    CreatedAt      = dateTime.Now,
                    EmailConfirmed = true,
                    Role           = request.Role,
                    //Companies      = request.Role == Role.User ? await request.GetUserCompany(sender) : null
                };

                var result = await identityManager.UserManager.CreateAsync(user, request.Password);

                if (!result.Succeeded)
                {
                    throw new BadRequestException(result);
                }

                var addRole = await identityManager.UserManager.AddToRoleAsync(user, request.Role.ToString());

                if (!addRole.Succeeded)
                {
                    throw new BadRequestException(addRole);
                }

                return user.Id.ToString();
            }
        }
    }
}
