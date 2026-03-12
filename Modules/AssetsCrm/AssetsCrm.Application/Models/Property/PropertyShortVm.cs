namespace PropertyCrm.Application.Models.Property
{
    public class PropertyShortVm
    {
        public Guid Id { get; set; }

        public string name { get; set; }

        public static PropertyShortVm Create(Domain.Entities.Property property)
        {
            return new()
            {
                Id = property.Id,
                name = property.Code
            };
        }
    }
}
