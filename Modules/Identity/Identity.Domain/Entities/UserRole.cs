using Claro.Domain;
using Microsoft.AspNetCore.Identity;

namespace Identity.Domain.Entities
{
    public class UserRole : IdentityUserRole<Guid>
    {
        public User User { get; set; }

        public Role Role { get; set; }
    }
}
