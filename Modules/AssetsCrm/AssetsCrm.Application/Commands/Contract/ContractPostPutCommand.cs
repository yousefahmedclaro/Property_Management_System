namespace PropertyCrm.Application.Commands.Contract
{
    public class ContractPostPutCommand
    {

        public Guid OwnerId { get; set; }

        public Guid RenterId { get; set; }

        public Guid PropertyId { get; set; }

        public string OwnerPhoneNumber { get; set; }

        public string RenterPhoneNumber { get; set; }

        public DateTimeOffset EndDate { get; set; }

        public int RentDuaration { get; set; }

        public decimal MonthlyRentAmount { get; set; }
    }
}
