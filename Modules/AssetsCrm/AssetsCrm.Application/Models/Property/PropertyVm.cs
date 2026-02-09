namespace PropertyCrm.Application.Models.Property
{
    public class PropertyVm
    {
        public string Code { get; set; }

        public decimal Price { get; set; }

        public int Size { get; set; }

        public string IsAvailable { get; set; }

        public int BuildingNumber { get; set; }

        public string Owner { get; set; }
        public Guid OwnerId { get; set; }

        public string Location { get; set; }

        public string CategoryName { get; set; }


        public static PropertyVm Create(PropertyCrm.Domain.Entities.Property property)
        {
            return new PropertyVm
            {
                Code =  property.Code,
                Owner = property.Owner?.Name,
                CategoryName = property.Category.Name,
                Location = property.Location?.Name,
                Price = property.Price,
                Size = property.Size,
                IsAvailable = property.IsAvailable ? "Available" : "Not Available",
                BuildingNumber = property.FloorNumber,
                OwnerId = property.OwnerId,       
            };
        }
    }
}
