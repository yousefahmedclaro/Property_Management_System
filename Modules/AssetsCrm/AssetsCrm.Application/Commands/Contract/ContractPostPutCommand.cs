namespace PropertyCrm.Application.Commands.Contract
{
    public class ContractPostPutCommand
    {
        public Guid OwnerId { get; set; }

        public Guid RenterId { get; set; }

        public Guid PropertyId { get; set; }

        public DateTimeOffset StartData { get; set; }

        public int RentDuaration { get; set; }

        public decimal MonthlyRentAmount { get; set; }

        public int AnnualIncreament { get; set; }

        public decimal Insurance { get; set; }
    }
}
