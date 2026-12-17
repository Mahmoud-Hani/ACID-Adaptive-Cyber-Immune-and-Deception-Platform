namespace ACID.Application.DTOs.Mappings;

public sealed record MappingContract
{
    public required string MappingVersion { get; init; }
    public required string DetectionId { get; init; }
    public required string DetectionType { get; init; }
    public required string Status { get; init; }
    public required string AttackVersion { get; init; }
    public required DateTime MappedAt { get; init; }
    public required string MappedBy { get; init; }
    public required IReadOnlyList<AttackTechniqueContract> Techniques { get; init; }
}