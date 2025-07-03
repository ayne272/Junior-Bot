namespace Junior.Domain.Models;

public class Chat
{
    public long Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public IReadOnlyList<Member> Members => members.AsReadOnly();
    private readonly List<Member> members = new();

    private Chat() { }
    public static Chat Create(long id, string title)
    {
        return new Chat() { Id = id, Title = title };
    }

    public Member Add(User user)
    {
        if (members.Any(m => m.UserId == user.Id))
        {
            throw new InvalidOperationException($"User {user.Id} is already a member of this chat {Id}.");
        }

        var newMember = Member.Create(this, user);
        members.Add(newMember);
        return newMember;
    }
}
