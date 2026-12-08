namespace TwitterClone.Domain;

public class Tweet:BaseEntity
{
    private Guid _userId;
    private string _content= null! ;
    
    public Tweet(): base(Guid.NewGuid())
    {
    
    }    
    public Guid UserId
    {
        get{return _userId;}
        set{_userId= value;}
    }
    public required string Content
    {
        get{return _content;}
        set{ _content=value;}
    }    
}
