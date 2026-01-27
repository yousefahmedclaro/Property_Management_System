using AssetsCrm.Domain.JsonObjects;
using Claro.Domain.Models;
using Claro.Domain.ValueObjects;

namespace AssetsCrm.Domain.Entities
{
    public class Study : AuditableEntity<Guid>
    {
        public required LocalizedString Name { get; set; }

        public string EvaluatedBy { get; set; }

        public DateTimeOffset EvaluatedAt { get; set; }

        private decimal? _marketValue;
        public decimal? MarketValue
        {
            get => _marketValue;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(MarketValue), "Market value must have a positive value");
                _marketValue = value;
            }
        }

        private decimal? _rentalValue;
        public decimal? RentalValue
        {
            get => _rentalValue;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(RentalValue), "Rental value must have a positive value");
                _rentalValue = value;
            }
        }

        public decimal? Irr
        {
            get
            {
                if (MarketValue is null || RentalValue is null)
                    return null;

                return (MarketValue / (RentalValue * 12)) * 100;
            }
        }

        public string FinalReport { get; set; }

        public string StudyExcelUrl { get; set; }
        public string StudyWordUrl { get; set; }

        public List<Value> Values { get; set; }

        public List<JsonTag> Tags { get; set; }

        public List<StudyStatusJson> Status { get; set; }

        public Asset Asset { get; set; }
        public Guid AssetId { get; set; }

    }
}
