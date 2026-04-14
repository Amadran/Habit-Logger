namespace adonet_practice;

public sealed record Habit {
    public uint ID { get; init; } = default;
    public required string Name { get; init; }
    public string Description { get; init; } = "";
    public HabitType Type { get; init; }
}

public enum HabitType
{
    Productive = 0,
    Health,
    Mental,
}
