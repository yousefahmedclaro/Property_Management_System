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

        public DateTimeOffset ContractSignDate { get; set; }
        public DateTimeOffset StartDate { get; set; }

        public decimal ContractCost { get; set; }

        public string Notes { get; set; }

        public int Duration { get; set; }

        public int AnnualIncreament { get; set; }

        public decimal Insurance { get; set; }

        public RentalDuration? RentalDuration { get; set; }
        public Guid? RentalDurationId { get; set; }

    }
}
