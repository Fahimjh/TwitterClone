namespace TwitterClone.Domain;

public class Notification: BaseEntity
{    
    private Guid _userId;
    private string _type= null! ;      
    private string? _message;
    private bool _isRead;          

     public Notification(): base(Guid.NewGuid())
    {
        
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
    public string? Message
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
