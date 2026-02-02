using Claro.Domain.Models;

namespace PropertyCrm.Domain.Entities
{
    public class Contracts : AuditableEntity<Guid>
    {
        public Property Property { get; set; }
        public Guid PropertyId { get; set; }

        public Owner Owner { get; set; }
        public Guid OwnerId { get; set; }

        public Renter Renter { get; set; }
        public Guid RenterId { get; set; }

        public DateTimeOffset StartDate { get; set; }

        public DateTimeOffset EndDate { get; set; }

        public decimal MonthlyRentAmount { get; set; }

        public decimal DailyRentAmount { get;set; }

        public string Notes { get; set; }

    }
}
