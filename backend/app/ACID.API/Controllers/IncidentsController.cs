using ACID.Application.Abstractions;
using ACID.Application.DTOs.Incidents;
using Microsoft.AspNetCore.Mvc;

namespace ACID.API.Controllers;

[Route("api/v1/incidents")]
[ApiController]
public sealed class IncidentsController : ControllerBase
{
    private readonly IIncidentStorage _incidentStorage;

    public IncidentsController(IIncidentStorage incidentStorage)
    {
        _incidentStorage = incidentStorage;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<IncidentContract>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<IncidentContract>> GetAll()
    {
        return Ok(_incidentStorage.GetAll());
    }

    [HttpGet("{incidentId}")]
    [ProducesResponseType(typeof(IncidentContract), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<IncidentContract> GetById(string incidentId)
    {
        var incident = _incidentStorage.GetById(incidentId);
        return incident is null ? IncidentNotFound() : Ok(incident);
    }

    [HttpGet("{incidentId}/evidence")]
    [ProducesResponseType(typeof(IReadOnlyList<EvidenceItemContract>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<IReadOnlyList<EvidenceItemContract>> GetEvidence(string incidentId)
    {
        var incident = _incidentStorage.GetById(incidentId);
        return incident is null ? IncidentNotFound() : Ok(incident.Evidence);
    }

    [HttpGet("{incidentId}/timeline")]
    [ProducesResponseType(typeof(IReadOnlyList<TimelineEntryContract>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<IReadOnlyList<TimelineEntryContract>> GetTimeline(string incidentId)
    {
        var incident = _incidentStorage.GetById(incidentId);
        return incident is null ? IncidentNotFound() : Ok(incident.Timeline);
    }

    private ObjectResult IncidentNotFound() =>
        Problem(title: "Incident not found.", statusCode: StatusCodes.Status404NotFound);
}