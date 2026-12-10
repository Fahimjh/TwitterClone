namespace TwitterClone.Domain;

public class SystemNotification: Notification
{
    public SystemNotification(): base("System")
    {
        
    }
    public void AddMessage(string message)
    {
        Message = message;
    }
}
