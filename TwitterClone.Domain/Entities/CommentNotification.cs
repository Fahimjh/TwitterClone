namespace TwitterClone.Domain;

public class CommentNotification: Notification
{
    public CommentNotification(Guid commentByUserId): base("Comment")
    {
        CommentByUserId= commentByUserId;
    }
    public Guid CommentByUserId {get; set;}
    public void AddMessage(string message)
    {
        Message = message;
    }
    public override string DescribeRecord()
    {
        string baseRecord= base.DescribeRecord();
        return $"{baseRecord}, CommentByUserId: {CommentByUserId}";
    }
}
