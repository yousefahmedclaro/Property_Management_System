using AssetsCrm.Domain.Enums;

namespace AssetsCrm.Domain.JsonObjects;

public class StudyStatusJson
{
    public StudyStatus Status { get; set; }

    public DateTimeOffset Date { get; set; }

}
