namespace PropertyCrm.Contract.Events;

public class CommentAddedEvent
{
    public string Text { get; set; }

    public Guid AssetId { get; set; }

    public string UserId { get; set; }
}
