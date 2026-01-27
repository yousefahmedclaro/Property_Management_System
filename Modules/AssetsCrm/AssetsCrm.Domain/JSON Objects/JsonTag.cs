using AssetsCrm.Domain.Enums;
using Claro.Domain.ValueObjects;

namespace AssetsCrm.Domain.JsonObjects;

public class JsonTag
{
    public Guid Id { get; set; }
    public LocalizedString Name { get; set; }
    public Category Category { get; set; }
}

