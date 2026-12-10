namespace TwitterClone.Domain;

public class FriendRequestNotification: Notification
{
    public FriendRequestNotification(Guid requestByUserId): base("FriendRequest")
    {
        RequestByUserId= requestByUserId;
    }
    public Guid RequestByUserId{get; set;}
    public void AddMessage(string message)
    {
        Message = message;
    }
}
