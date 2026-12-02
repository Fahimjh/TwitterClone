namespace TwitterClone.Domain;

public class User
{
    private Guid _id;
    private string? _userName;
    private string? _email;

    public Guid Id{ get{return _id;}}

    private User()
    {
        _id= Guid.NewGuid();
    }
    public string? UserName{
        get{return _userName;}
        set{_userName= value;}
        }
    public string? Email
    {
        get{return _email;}
        set{_email= value;}
    }

}
