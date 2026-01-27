using Claro.Domain.ValueObjects;

namespace Identity.Domain.JasonObjects
{
    public class Company
    {
        public Guid Id { get; set; }

        public LocalizedString Name { get; set; }
    }
}
