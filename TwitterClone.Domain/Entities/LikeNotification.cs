namespace TwitterClone.Domain;

public class LikeNotification: Notification
{
    public LikeNotification(Guid likeByUserId): base("like")
    {
        LikeByUserId= likeByUserId;
    }
    public Guid LikeByUserId{get; set;}
    public void AddMessage(string message)
    {
        Message = message;
    }
    public override string DescribeRecord()
    {
        string baseRecord= base.DescribeRecord();
        return $"{baseRecord}, LikeByUserId: {LikeByUserId}";
    }
}
