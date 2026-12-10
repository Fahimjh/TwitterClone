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
    public override string DescribeRecord()
    {
        return base.DescribeRecord();
    }
}
