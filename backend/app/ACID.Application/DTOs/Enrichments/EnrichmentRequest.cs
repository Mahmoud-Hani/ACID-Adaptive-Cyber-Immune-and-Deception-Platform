namespace ACID.Application.DTOs.Enrichments;

public sealed record EnrichmentRequest
{
    public required string Indicator { get; init; }
    public required string IndicatorType { get; init; }
    public required string? IncidentId { get; init; }
}