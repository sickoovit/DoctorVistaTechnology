namespace Shared.Entities;

public record RewardPoints
{
    public int Value { get; }
    public RewardPoints(int value)
    {
        if (value < 0) throw new ArgumentException("Points cannot be negative");
        Value = value;
    }
    public RewardPoints Add(int points) => new(Value + points);
    public RewardPoints Subtract(int points)
    {
        if (points > Value) throw new InvalidOperationException("Not enough points");
        return new(Value - points);
    }
}