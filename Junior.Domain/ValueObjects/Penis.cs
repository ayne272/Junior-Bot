namespace Junior.Domain.ValueObjects;

public class Penis
{
    public int Size { get; private set; }

    public void ApplyGrowth(int growthAmount)
    {
        Size = Math.Max(0, growthAmount);
    }
}
