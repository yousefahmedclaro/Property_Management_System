namespace PropertyCrm.Application.Models.Category
{
    public class CategoryVm
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public static CategoryVm Create(PropertyCrm.Domain.Entities.Category category)
        {
            return new()
            {
                Id = category.Id,
                Name = category.Name,
            };
        }
    }
}
