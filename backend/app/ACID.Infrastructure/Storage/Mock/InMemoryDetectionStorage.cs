using System.Collections.Concurrent;
using System.Text.Json;
using ACID.Application.Abstractions;
using ACID.Application.DTOs.Detections;
using ACID.Application.Enums;

namespace ACID.Infrastructure.Storage.Mock;

public sealed class InMemoryDetectionStorage : IDetectionStorage
{
    private static readonly JsonSerializerOptions SnakeCase = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    private readonly ConcurrentDictionary<string, DetectionContract> _detections = new();

    public StoreStatus Add(DetectionContract detection)
    {
        if (_detections.TryAdd(detection.DetectionId, detection))
            return StoreStatus.Created;

        // Compare as JSON: record equality compares lists by reference, not by content.
        var stored = JsonSerializer.Serialize(_detections[detection.DetectionId], SnakeCase);
        var incoming = JsonSerializer.Serialize(detection, SnakeCase);

        return stored == incoming ? StoreStatus.Duplicate : StoreStatus.Conflict;
    }

    public DetectionContract? GetById(string id) =>
        _detections.TryGetValue(id, out var detection) ? detection : null;
}