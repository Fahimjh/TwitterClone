namespace TwitterClone.Domain;

public class Notification: BaseEntity
{    
    private Guid _userId;
    private string _type= null!;      
    private string _message= null!;
    private bool _isRead;          

     public Notification(string notificationType): base(Guid.NewGuid())
    {
        _type= notificationType;
    }    
    public Guid UserId
    {
        get{return _userId;}
        set{_userId= value;}
    }
    public required string Type
    {
        get{return _type;}
        set{_type =value;}
    }
    public required string Message
    {
        get{return _message;}
        set{_message =value;}
    } 
    public bool IsRead
        {
            get { return _isRead; }
            set { _isRead = value; }
        }       
}
