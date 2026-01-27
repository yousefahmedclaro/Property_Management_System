using AssetsCrm.Domain.Entities;
using AssetsCrm.Domain.Enums;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Models;
using Claro.Domain.ValueObjects;

namespace AssetsCrm.Application.Models.Tags;

public class TagDto
{
    public Guid Id { get; set; }

    public LocalizedStringDto Name { get; set; }

    public Category Category { get; set; }

    public static  TagDto Create(Tag tag) => new()
    {
        Id       = tag.Id,
        Name     = tag.Name.ProjectTo<LocalizedStringDto, LocalizedString>(),
        Category = tag.Category
    };
}
