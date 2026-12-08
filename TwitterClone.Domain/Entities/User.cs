namespace TwitterClone.Domain;

public class User: BaseEntity
{
    private string _firstName= null! ;
    private string _lastName= null! ;
    private string _email= null! ;    
    private User(): base(Guid.NewGuid())
    {
        
    }    

    public required string FirstName
    {
        get{return _firstName;}
        set{_firstName= value;}
    }
    public required string LastName
    {
        get{return _lastName;}
        set{_lastName= value;}
    }
    public required string Email
    {
        get{return _email;}
        set{_email= value;}
    }
}
