namespace Junior.Domain.Models;

public class User
{
    public long Id { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public IReadOnlyCollection<Member> ChatMemberships => chatMemberships.AsReadOnly();
    private readonly List<Member> chatMemberships = [];

    private User() { }
    public static User Create(long id, string firstName, string lastName)
    {
        return new User() { Id = id, FirstName = firstName, LastName = lastName };
    }

    public void Update(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }
}
