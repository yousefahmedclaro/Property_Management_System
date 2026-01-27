using AssetsCrm.Domain.JsonObjects;

namespace AssetsCrm.Application.Models.Assets;

public class CommentVm
{
    public string Text { get; set; }

    public string Username { get; set; }

    public DateTimeOffset CreateAt { get; set; }

    public string UserEmail { get; set; }

    public bool IsResolve { get; set; }

    public Guid CommentId { get; set; }

    public static CommentVm Create(Comment comment) => new()
    {
        CommentId = comment.CommentId,
        Text = comment.Text,
        Username = comment.UserName,
        CreateAt = comment.CreateAt,
        UserEmail = comment.UserEmail,
        IsResolve = comment.IsResolve
    };

}
