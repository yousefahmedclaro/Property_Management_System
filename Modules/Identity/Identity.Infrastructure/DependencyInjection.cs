using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Claro.Application;
using Claro.Application.Common.Enums;
using Claro.Application.Common.Exceptions;
using Claro.Application.Common.Extensions;
using Claro.Domain;
using Claro.Infrastructure.Models;
using Claro.Infrastructure.Services;
using Identity.Application;
using Identity.Application.Interfaces;
using Identity.Domain.Entities;
using Identity.Infrastructure.Models;
using Identity.Infrastructure.TokenServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using IdentityOptions = Claro.Infrastructure.Models.IdentityOptions;

namespace Identity.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddIdentityInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration,
            IHostEnvironment env)
        {
            ConfigureIdentity(services, configuration);

            services.AddDbContext<IdentityDbContext>(
                ops =>
                {
                    ops.UseSqlServer(
                        configuration.GetConnectionString("DefaultConnection"),
                        o => o.MigrationsAssembly(typeof(IdentityDbContext).Assembly.FullName));

                    if (env.IsDevelopment())
                    {
                        ops.EnableSensitiveDataLogging();
                    }
                });

            services.AddScoped<IIdentityDbContext, IdentityDbContext>();

            services.AddIdentityApplication(configuration);


            return services;
        }

        public static async Task CreateDefaultUser(IIdentityManager identityManager)
        {
            if (identityManager is null)
            {
                throw new Exception("We can not seed data identityManager is null");
            }

            foreach (var role in EnumExtensions.ToArray<Role>())
            {
                var identityRole = new IdentityRole<Guid>(role.ToString());

                if (identityManager.RoleManager.Roles.All(r => r.Name != identityRole.Name))
                {
                    await identityManager.RoleManager.CreateAsync(identityRole);
                }
            }

            var user = new User
            {
                UserName       = "ahmed.ehab@claro.eg",
                Email          = "ahmed.ehab@claro.eg",
                PhoneNumber    = "+20 1550537070",
                CreatedAt      = DateTimeOffset.Now,
                EmailConfirmed = true,
                Role           = Role.Admin
            };

            var result = await identityManager.UserManager.CreateAsync(user, "Claro@2025");

            if (!result.Succeeded)
            {
                throw new BadRequestException(result);
            }

            var addRole = await identityManager.UserManager.AddToRoleAsync(user, Role.Admin.ToString());

            if (!addRole.Succeeded)
            {
                throw new BadRequestException(addRole);
            }
        }

        public static void ConfigureIdentity(this IServiceCollection services, IConfiguration configuration)
        {
            JwtSecurityTokenHandler.DefaultMapInboundClaims = false;
            JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

            services.AddIdentity<User, IdentityRole<Guid>>(opts =>
                {
                    opts.ClaimsIdentity.UserIdClaimType = AppClaims.Id;
                    opts.ClaimsIdentity.RoleClaimType = AppClaims.Roles;
                    opts.ClaimsIdentity.UserNameClaimType = AppClaims.UserName;
                    opts.SignIn.RequireConfirmedEmail = false;
                    opts.SignIn.RequireConfirmedPhoneNumber = false;
                    opts.User.RequireUniqueEmail = true;
                    opts.Password.RequiredLength = 8;
                    opts.Password.RequireNonAlphanumeric = false;
                    opts.Password.RequireLowercase = false;
                    opts.Password.RequireUppercase = false;
                    opts.Password.RequireDigit = false;
                    opts.Lockout.MaxFailedAccessAttempts = 5;
                    opts.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                })
                .AddRoles<IdentityRole<Guid>>()
                .AddErrorDescriber<LocalizedIdentityErrorDescriber>()
                .AddEntityFrameworkStores<IdentityDbContext>()
                .AddDefaultTokenProviders();

            services.AddAuthentication(
                    opts =>
                    {
                        opts.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                        opts.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                        opts.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                    })
                .AddJwtBearer(
                    opts =>
                    {
                        opts.RequireHttpsMetadata = false;
                        opts.SaveToken = true;

                        opts.TokenValidationParameters = new TokenValidationParameters
                        {
                            NameClaimType = AppClaims.UserName,
                            RoleClaimType = AppClaims.Roles,
                            ValidateIssuer = configuration["Jwt:Issuer"] is not null,
                            ValidIssuer = configuration["Jwt:Issuer"],
                            ValidateAudience = false,
                            ValidAudience = configuration["Jwt:Issuer"],
                            ClockSkew = TimeSpan.Zero, // remove delay of token when expire
                            ValidateIssuerSigningKey = true,
                            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                                configuration["Jwt:Key"]
                                ?? throw new InvalidOperationException("Jwt key can not be null")))
                        };

                        opts.Events = new JwtBearerEvents
                        {
                            OnMessageReceived = context =>
                            {
                                var accessToken = context.Request.Query["access_token"];

                                var path = context.HttpContext.Request.Path;

                                if (!string.IsNullOrEmpty(accessToken) &&
                                    path.StartsWithSegments("/Hub", StringComparison.OrdinalIgnoreCase))
                                {
                                    context.Token = accessToken; // Read the token out of the query LocalizedStringDto
                                }

                                return Task.CompletedTask;
                            }
                        };
                    });

            services.AddAuthorization();

            services.AddTransient<ITokenService, TokenService>();


            services.AddScoped<ITokenGeneratorService, TokenGeneratorService>();
            services.AddScoped<ITokenValidatorService, TokenValidatorService>();


            services
                .AddScoped<IIdentityManager, IdentityManager>();


            services.AddSingleton<IApplicationUserService, ApplicationUserService>();

            services.Configure<IdentityOptions>(config =>
            {
                config.RestrictSingleLogin = false;
                config.LogoutOnNewLogin = false;
                config.RestrictSingleDevice = false;
                config.NumericVerificationToken = true;
                config.NumericTokenLength = 4;
                config.SessionExpirationPeriod = 1;
                config.TokenExpirationPeriod = 1;
                config.TokenResetPeriod = 1;
                config.AcceptedCodes = EnumExtensions.ToArray<PhoneNumberCode>();
            });

            services.Configure<JwtConfig>(config =>
            {
                config.Key = configuration["Jwt:Key"];
                config.Issuer = configuration["Jwt:Issuer"];
                config.ExpirationPeriod = 1;
            });
        }
    }
}
