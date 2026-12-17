namespace ACID.Application.DTOs.Incidents;

public sealed record CtiSummaryContract
{
    public required string Status { get; init; }
    public required string? EnrichmentId { get; init; }
    public required string? Source { get; init; }
    public required IReadOnlyList<string> Tags { get; init; }
    public required double? Confidence { get; init; }
    public required DateTime? FetchedAt { get; init; }
}