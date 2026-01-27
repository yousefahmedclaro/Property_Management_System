namespace AssetsCrm.Domain.JsonObjects
{
    public class Value
    {
        public Guid Id { get; set; }
        public double Price { get; set; }

        public DateTimeOffset EvaluatedAt { get; set; }

        public string EvaluatedBy { get; set; }

        public bool IsCurrent { get; set; }

        public string Report { get; set; }

        public bool IsFinal { get; set; }

        public bool Detailed { get; set; }

        public bool IsRental { get; set; }
    }
}
