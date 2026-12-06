using ACID.Application.DTOs.Enrichments;

namespace ACID.Application.Abstractions;

public interface ICtiClient
{
    Task<EnrichmentContract> EnrichAsync(EnrichmentRequest request, CancellationToken cancellationToken);
}