namespace AssetsCrm.Domain.JsonObjects;

public class Comment
{
    public Guid CommentId { get; set; }
    public string UserName { get; set; }
    public string UserEmail { get; set; }

    public string UserId { get; set; }

    public bool IsResolve { get; set; }

    public string Text { get; set; }

    public DateTimeOffset CreateAt { get; set; }

}
