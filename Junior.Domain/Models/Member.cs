using Junior.Domain.Interfaces;
using Junior.Domain.ValueObjects;

namespace Junior.Domain.Models;

public record GrowthResult(int GrowthAmount, int NewSize);

public class Member
{
    public long ChatId { get; private set; }
    public long UserId { get; private set; }
    public Chat? Chat { get; private set; }
    public User? User { get; private set; }
    public Penis Penis { get; private set; } = new();

    private Member() { }
    internal static Member Create(Chat chat, User user)
    {
        return new Member { Chat = chat, ChatId = chat.Id, User = user, UserId = user.Id };
    }

    public GrowthResult Grow(IGrowthStrategy growthStrategy)
    {
        var calculation = growthStrategy.CalculateGrowth();
        Penis.ApplyGrowth(calculation);

        return new GrowthResult(calculation, Penis.Size);
    }
}
