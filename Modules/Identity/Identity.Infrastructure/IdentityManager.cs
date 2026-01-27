using Identity.Application.Interfaces;
using Identity.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Identity.Infrastructure
{
    public class IdentityManager(
        SignInManager<User> singInManager,
        UserManager<User> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        ITokenGeneratorService tokenGenerator,
        ITokenValidatorService tokenValidator)
        : IIdentityManager
    {
        public SignInManager<User> SignInManager { get; } = singInManager;
        public UserManager<User> UserManager { get; } = userManager;
        public RoleManager<IdentityRole<Guid>> RoleManager { get; } = roleManager;
        public ITokenGeneratorService TokenGenerator { get; } = tokenGenerator;
        public ITokenValidatorService TokenValidator { get; } = tokenValidator;
    }
}
