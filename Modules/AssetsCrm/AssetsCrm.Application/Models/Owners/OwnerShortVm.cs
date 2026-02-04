using Claro.Application.Common.Models;
using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Application.Models.Owners
{
    public class OwnerShortVm
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public static OwnerShortVm Create(Owner owner)
        {
            return new()
            {
                Id = owner.Id,
                Name = owner.Name
            };
        }
    }
}
