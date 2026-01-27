using AssetsCrm.Domain.Enums;
using AssetsCrm.Domain.JsonObjects;
using Claro.Domain.Models;
using Claro.Domain.ValueObjects;

namespace AssetsCrm.Domain.Entities;

public class Tag : AuditableEntity
{
    public Guid Id { get; set; }

    public LocalizedString Name { get; set; }

    public Category Category { get; set; }

}
