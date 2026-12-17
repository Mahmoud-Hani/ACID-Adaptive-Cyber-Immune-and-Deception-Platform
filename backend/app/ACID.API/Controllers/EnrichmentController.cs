using System.Net;
using System.Net.Sockets;
using ACID.Application.Abstractions;
using ACID.Application.DTOs.Enrichments;
using ACID.Application.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ACID.API.Controllers;

[Route("api/v1/enrich")]
[ApiController]
public sealed class EnrichmentController : ControllerBase
{
    private readonly ICtiClient _ctiClient;
    private readonly IContractValidator _contractValidator;

    public EnrichmentController(ICtiClient ctiClient, IContractValidator contractValidator)
    {
        _ctiClient = ctiClient;
        _contractValidator = contractValidator;
    }

    [HttpPost]
    [ProducesResponseType(typeof(EnrichmentContract), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status502BadGateway)]
    public async Task<ActionResult<EnrichmentContract>> Enrich(
        EnrichmentRequest request,
        CancellationToken cancellationToken)
    {
        if (request.IndicatorType != "ipv4" || !IsIpv4(request.Indicator))
        {
            return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                ["/indicator"] = ["indicator must be an IPv4 address and indicator_type must be \"ipv4\"."]
            })
            {
                Title = "Invalid enrichment request."
            });
        }

        var enrichment = await _ctiClient.EnrichAsync(request, cancellationToken);

        var validation = _contractValidator.Validate(ContractTypes.Enrichment, enrichment);
        if (!validation.IsValid)
        {
            return Problem(
                title: "CTI response does not match contracts/v1/enrichment.schema.json.",
                statusCode: StatusCodes.Status502BadGateway);
        }

        return Ok(enrichment);
    }

    private static bool IsIpv4(string value) =>
        value.Count(c => c == '.') == 3
        && IPAddress.TryParse(value, out var address)
        && address.AddressFamily == AddressFamily.InterNetwork;
}
