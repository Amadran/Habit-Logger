namespace adonet_practice;

public sealed record HabitRecord {
    public uint ID { get; init; } = default;
    public uint HabitId { get; init; }
    public uint UserId { get; init; }
    public string Notes { get; init; } = "";
    public DateTime Timestamp { get; init; }
}