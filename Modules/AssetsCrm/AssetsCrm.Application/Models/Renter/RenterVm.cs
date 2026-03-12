namespace PropertyCrm.Application.Models.Renter
{
    public class RenterVm
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public decimal Budget { get; set; }

        public static RenterVm Create(PropertyCrm.Domain.Entities.Renter renter)
        {
            return new()
            {
                Id = renter.Id,
                Name = renter.Name,
                PhoneNumber = renter.PhoneNumber,
                Email = renter.Email,
                Budget = renter.Budget,
            };
        }
    }
}
