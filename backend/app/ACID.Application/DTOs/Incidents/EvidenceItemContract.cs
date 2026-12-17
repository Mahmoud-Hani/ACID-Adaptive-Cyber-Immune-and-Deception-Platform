namespace ACID.Application.DTOs.Incidents;

public sealed record EvidenceItemContract
{
    public required string EventId { get; init; }
    public required string RawRef { get; init; }
    public required string? PcapReference { get; init; }
}