namespace ACID.Application.DTOs.Enrichments;

public sealed record EnrichmentContract
{
    public required string Indicator { get; init; }
    public required bool? Match { get; init; }
    public required string Source { get; init; }
    public required IReadOnlyList<string> Tags { get; init; }
    public required double? Confidence { get; init; }
    public required DateTime FetchedAt { get; init; }
    public required bool Stale { get; init; }
    public required string? Error { get; init; }
}