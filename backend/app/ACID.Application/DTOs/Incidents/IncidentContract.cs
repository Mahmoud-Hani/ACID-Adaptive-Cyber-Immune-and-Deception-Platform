using ACID.Application.DTOs.Mappings;

namespace ACID.Application.DTOs.Incidents;

public sealed record IncidentContract
{
    public required string IncidentId { get; init; }
    public required string IncidentVersion { get; init; }
    public required string Title { get; init; }
    public required IReadOnlyList<string> DetectionTypes { get; init; }
    public required string Status { get; init; }
    public required string Severity { get; init; }
    public required string Explanation { get; init; }
    public required string SourceIp { get; init; }
    public required IReadOnlyList<string> TargetIps { get; init; }
    public required DateTime FirstSeen { get; init; }
    public required DateTime LastSeen { get; init; }
    public required DateTime CreatedAt { get; init; }
    public required DateTime UpdatedAt { get; init; }
    public required IReadOnlyList<string> DetectionIds { get; init; }
    public required IReadOnlyList<EvidenceItemContract> Evidence { get; init; }
    public required IReadOnlyList<TimelineEntryContract> Timeline { get; init; }
    public required IReadOnlyList<AttackTechniqueContract> Techniques { get; init; }
    public required string? AttackVersion { get; init; }
    public required CtiSummaryContract Cti { get; init; }
}