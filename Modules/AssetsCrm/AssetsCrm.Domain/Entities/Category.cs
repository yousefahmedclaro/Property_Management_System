using Claro.Domain.Models;

namespace PropertyCrm.Domain.Entities
{
    public class Category : AuditableEntity<Guid>
    {
        public string Name { get; set; }

        public List<Property> Properties { get; set; }
    }
}
