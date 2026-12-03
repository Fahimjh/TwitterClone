namespace TwitterClone.Domain;

public class User
{
    private Guid _id;
    private string? _userName;
    private string? _email;
    private DateTime _createdAt;
    private DateTime _modifiedAt;

    private User()
    {
        _id= Guid.NewGuid();
        _createdAt= DateTime.UtcNow;
    }
    public Guid Id{ get{return _id;}}

    public string? UserName{
        get{return _userName;}
        set{_userName= value;}
        }
    public string? Email
    {
        get{return _email;}
        set{_email= value;}
    }
    public DateTime CreatedAt
    {
        get{return _createdAt;}
    }
    public DateTime ModifiedAt
    {
        get{return _modifiedAt;}
        set{_modifiedAt = value;}
    }
}
