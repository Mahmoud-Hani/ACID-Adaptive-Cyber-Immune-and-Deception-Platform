namespace ACID.Application.DTOs.Incidents;

public sealed record TimelineEntryContract
{
    public required DateTime Timestamp { get; init; }
    public required string EntryType { get; init; }
    public required string? RefId { get; init; }
    public required string Description { get; init; }
}