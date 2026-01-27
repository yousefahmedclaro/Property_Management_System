using Claro.Domain.ValueObjects;

namespace AssetsCrm.Contract.Models
{
    public class CompanyContract
    {
        public Guid Id { get; set; }

        public LocalizedString Name { get; set; }
    }
}
