using AssetsCrm.Domain.JsonObjects;
using Claro.Domain.Models;
using Claro.Domain.ValueObjects;

namespace AssetsCrm.Domain.Entities;

public class Asset : AuditableEntity<Guid>, IHasDomainEvent
{
    public string Code { get; set; }

    public LocalizedString Name { get; set; }

    public LocalizedString Description { get; set; }

    public PointOnMap PointOnMap { get; set; }

    public AssetLocation Location { get; set; }
    public Guid LocationId { get; set; }

    public AssetProject Project { get; set; } // ToDo Rename to "Order"
    public Guid ProjectId { get; set; }

    //ToDo 
    #region Old and need to move to study 
    //public Value Value { get; set; }
    //public Value RentalValue { get; set; }

    //public List<Value> Values { get; set; }
    public List<AssetImage> Images { get; set; }

    public List<Comment> Comments { get; set; }

    #endregion

    public List<JsonTag> Tags { get; set; }

    public Company Company { get; set; }
    public Guid? CompanyId { get; set; }

    public Guid LastStudyId { get; set; }

    public List<OrderAssets> OrderAssets { get; set; }

    public List<Study> Studies { get; set; }

    public List<DomainEvent> DomainEvents { get; } = new();
}
