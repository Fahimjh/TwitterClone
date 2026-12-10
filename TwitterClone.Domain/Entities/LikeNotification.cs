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
}
