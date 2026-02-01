using AssetsCrm.Domain.Enums;

namespace PropertyCrm.Application.Models.Property
{
    public class PropertyVm
    {
        public string Code { get; set; }

        public string Category { get; set; }

        public decimal Price { get; set; }

        public int Size { get; set; }

        public string IsAvailable { get; set; } 

        public string Location { get; set; }

        public int FloorNumber { get; set; }

        public string Owner { get; set; }

        public Guid OwnerId { get; set; }



        public static PropertyVm Create(AssetsCrm.Domain.Entities.Property property)
        {
            return new PropertyVm
            {
                Code =  property.Code,
                Category = property.Category.ToString(),
                Price = property.Price,
                Size = property.Size,
                IsAvailable = property.IsAvailable ? "Available" : "Not Available",
                Location = property.Location,
                FloorNumber = property.FloorNumber,
                Owner = property.Owner?.Name,
                OwnerId = property.OwnerId,       
            };
        }
    }
}
