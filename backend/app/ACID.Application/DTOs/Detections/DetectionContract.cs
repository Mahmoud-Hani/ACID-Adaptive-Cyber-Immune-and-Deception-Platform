namespace ACID.Application.DTOs.Detections;

public sealed record DetectionContract
{
    public required string DetectionId { get; init; }
    public required string DetectionVersion { get; init; }
    public required string DetectionType { get; init; }
    public required DateTime DetectedAt { get; init; }
    public required string SourceIp { get; init; }
    public required IReadOnlyList<string> DestinationIps { get; init; }
    public required IReadOnlyList<int> DestinationPorts { get; init; }
    public required DateTime WindowStart { get; init; }
    public required DateTime WindowEnd { get; init; }
    public required string Metric { get; init; }
    public required int ObservedValue { get; init; }
    public required int Threshold { get; init; }
    public required string Severity { get; init; }
    public required string Explanation { get; init; }
    public required string DetectorVersion { get; init; }
    public required IReadOnlyList<string> EvidenceEventIds { get; init; }
}