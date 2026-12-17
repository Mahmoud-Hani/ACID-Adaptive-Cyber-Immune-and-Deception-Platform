namespace ACID.Application.DTOs.Mappings;

public sealed record AttackTechniqueContract
{
    public required string TechniqueId { get; init; }
    public required string TechniqueName { get; init; }
    public required string TacticId { get; init; }
    public required string TacticName { get; init; }
    public required string Confidence { get; init; }
    public required string Reason { get; init; }
    public required IReadOnlyList<string> EvidenceEventIds { get; init; }
    public required string ValidationStatus { get; init; }
}