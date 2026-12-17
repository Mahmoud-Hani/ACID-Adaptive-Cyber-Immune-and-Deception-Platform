using System.Text.Json;
using System.Text.Json.Serialization;
using ACID.Application.Abstractions;
using ACID.Application.DTOs.Incidents;

namespace ACID.Infrastructure.Storage.Mock;

public sealed class FixtureIncidentStorage : IIncidentStorage
{
    private static readonly JsonSerializerOptions ContractJson = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    private readonly Dictionary<string, IncidentContract> _incidents;

    public FixtureIncidentStorage()
    {
        var directory = Path.Combine(AppContext.BaseDirectory, "contracts", "v1", "examples", "incident", "valid");

        _incidents = Directory
            .GetFiles(directory, "*.json")
            .Order()
            .Select(path => JsonSerializer.Deserialize<IncidentContract>(File.ReadAllText(path), ContractJson)!)
            .ToDictionary(incident => incident.IncidentId);
    }

    public IReadOnlyList<IncidentContract> GetAll() => _incidents.Values.ToList();

    public IncidentContract? GetById(string id) =>
        _incidents.TryGetValue(id, out var incident) ? incident : null;
}