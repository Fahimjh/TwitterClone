namespace TwitterClone.Domain;

public class Retweet: BaseEntity
{    
    private Guid _userId;
    private Guid _tweetId;
    private string _comment= null! ;    
    
    public Retweet(): base(Guid.NewGuid())
    {
    
    }
    
    public Guid UserId
    {
        get{return _userId;}
        set{_userId= value;}
    }
    public Guid TweetId
    {
        get{return _tweetId;}
        set{_tweetId= value;}
    }
    public required string Comment
    {
        get{return _comment;}
        set{_comment =value;}
    }     
}
