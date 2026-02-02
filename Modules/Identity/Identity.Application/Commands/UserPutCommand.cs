using Claro.Application.Common.Exceptions;
using Claro.Application.Common.Interfaces;
using Claro.Domain;
using FluentValidation;
using Identity.Application.Interfaces;
using Identity.Application.Resources.Accounts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Identity.Application.Commands
{
    public class UserPutCommand : UserPostPutCommon, IRequest
    {
        public class Validator : UserPostCommonValidator<UserPutCommand>
        {
            public Validator()
            {
                RuleFor(c => c.Email).NotEmpty().EmailAddress();

                When(c => c.Password is not null,
                    () =>
                    {
                        RuleFor(c => c.ConfirmPassword)
                            .Must((m, confirm) => m.Password == confirm)
                            .WithMessage(string.Format(AccountsRes.ConfirmPassword));
                    });
            }
        }

        public class Handler(IIdentityDbContext context, IIdentityManager identityManager, IClaroSender sender)
            : IRequestHandler<UserPutCommand>
        {
            public async Task Handle(UserPutCommand request, CancellationToken ct)
            {
                var user = await context.Users
                    .FirstOrDefaultAsync(c => c.Email == request.Email, ct);

                if (user is null)
                {
                    throw new NotFoundException();
                }

                user.Name = request.FullName.ToFullName();
                user.PhoneNumber = request.PhoneNumber;

                if (user.Role == Role.User)
                {
                    //user.Companies.RemoveAll(c => true);

                    //user.Companies.AddRange(await request.GetUserCompany(sender));
                }

                if (request.Password is not null)
                {
                    var hashedNewPassword =
                        identityManager.UserManager.PasswordHasher.HashPassword(user, request.Password);

                    user.PasswordHash = hashedNewPassword;
                }

                await context.SaveChangesAsync(ct);
            }
        }
    }
}
