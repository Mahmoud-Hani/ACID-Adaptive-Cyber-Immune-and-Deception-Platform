namespace ACID.Application.DTOs.Events;

public sealed record EventContract
{
    public required string EventId { get; init; }
    public required string EventVersion { get; init; }
    public required DateTime Timestamp { get; init; }
    public required string EventType { get; init; }
    public required string SourceIp { get; init; }
    public required int? SourcePort { get; init; }
    public required string DestinationIp { get; init; }
    public required int? DestinationPort { get; init; }
    public required string Protocol { get; init; }
    public required int? IcmpType { get; init; }
    public required int? IcmpCode { get; init; }
    public required string? Service { get; init; }
    public required string? ConnectionState { get; init; }
    public required string SensorId { get; init; }
    public required double? Duration { get; init; }
    public required long? SourcePackets { get; init; }
    public required long? DestinationPackets { get; init; }
    public required long? SourceBytes { get; init; }
    public required long? DestinationBytes { get; init; }
    public required string? Outcome { get; init; }
    public required string? Username { get; init; }
    public required int? AuthAttempts { get; init; }
    public required string RawRef { get; init; }
    public required string? PcapReference { get; init; }
}