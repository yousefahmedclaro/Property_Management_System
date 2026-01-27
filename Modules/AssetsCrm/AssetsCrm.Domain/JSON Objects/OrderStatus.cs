using AssetsCrm.Domain.Enums;

namespace AssetsCrm.Domain.JsonObjects;

public class OrderStatus
{
    public Guid Id { get; set; }

    public Status Status { get; set; }

    public DateTimeOffset Date  { get; set; }

}
