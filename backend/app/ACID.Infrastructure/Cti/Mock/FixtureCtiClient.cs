using System.Text.Json;
using System.Text.Json.Serialization;
using ACID.Application.Abstractions;
using ACID.Application.DTOs.Enrichments;

namespace ACID.Infrastructure.Cti.Mock;

/// <summary>
/// Mock CTI client (W1-BE-03), matching the AI 1 offline fixtures:
/// 10.10.10.20 = hit, 192.0.2.99 = offline, any other indicator = no-hit.
/// Replaced by an HTTP client for the CTI service in T10.
/// </summary>
public sealed class FixtureCtiClient : ICtiClient
{
    private const string HitIndicator = "10.10.10.20";
    private const string OfflineIndicator = "192.0.2.99";

    private static readonly JsonSerializerOptions ContractJson = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    private readonly string _examplesDirectory =
        Path.Combine(AppContext.BaseDirectory, "contracts", "v1", "examples", "enrichment", "valid");

    public Task<EnrichmentContract> EnrichAsync(EnrichmentRequest request, CancellationToken cancellationToken)
    {
        var fileName = request.Indicator switch
        {
            HitIndicator => "hit.json",
            OfflineIndicator => "offline.json",
            _ => "no-hit.json"
        };

        var fixture = JsonSerializer.Deserialize<EnrichmentContract>(
            File.ReadAllText(Path.Combine(_examplesDirectory, fileName)), ContractJson)!;

        return Task.FromResult(fixture with
        {
            Indicator = request.Indicator,
            FetchedAt = DateTime.UtcNow
        });
    }
}
