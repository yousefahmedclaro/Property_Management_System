using Claro.Application;
using Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Identity.Application
{
    public interface IIdentityDbContext : IClaroDbContext
    {
        public DbSet<User> Users { get; }
        public DbSet<Session> Sessions { get; }
        public DbSet<UserRole> UserRoles { get; }
    }
}
