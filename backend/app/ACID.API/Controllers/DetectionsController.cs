using ACID.Application.Abstractions;
using ACID.Application.DTOs.Common;
using ACID.Application.DTOs.Detections;
using ACID.Application.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ACID.API.Controllers;

[Route("api/v1/detections")]
[ApiController]
public sealed class DetectionsController : ControllerBase
{
    private readonly IContractValidator _contractValidator;
    private readonly IEventStorage _eventStorage;
    private readonly IDetectionStorage _detectionStorage;

    public DetectionsController(
        IContractValidator contractValidator,
        IEventStorage eventStorage,
        IDetectionStorage detectionStorage)
    {
        _contractValidator = contractValidator;
        _eventStorage = eventStorage;
        _detectionStorage = detectionStorage;
    }

    [HttpPost]
    [ProducesResponseType(typeof(IngestionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(IngestionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public ActionResult<IngestionResponse> Create(DetectionContract detection)
    {
        var validation = _contractValidator.Validate(ContractTypes.Detection, detection);
        if (!validation.IsValid)
        {
            return ValidationProblem(new ValidationProblemDetails(
                new Dictionary<string, string[]>(validation.Errors))
            {
                Title = "Detection does not match contracts/v1/detection.schema.json."
            });
        }

        var missing = detection.EvidenceEventIds
            .Where(eventId => !_eventStorage.Exists(eventId))
            .ToArray();

        if (missing.Length > 0)
        {
            return Problem(
                title: "One or more evidence events were not found.",
                detail: string.Join(", ", missing),
                statusCode: StatusCodes.Status404NotFound);
        }

        return _detectionStorage.Add(detection) switch
        {
            StoreStatus.Created => CreatedAtAction(
                nameof(GetById),
                new { detectionId = detection.DetectionId },
                new IngestionResponse(detection.DetectionId, "created")),

            StoreStatus.Duplicate => Ok(new IngestionResponse(detection.DetectionId, "duplicate")),

            _ => Problem(
                title: "A detection with this detection_id already exists with different content.",
                statusCode: StatusCodes.Status409Conflict)
        };
    }

    [HttpGet("{detectionId}")]
    [ProducesResponseType(typeof(DetectionContract), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<DetectionContract> GetById(string detectionId)
    {
        var detection = _detectionStorage.GetById(detectionId);
        return detection is null
            ? Problem(title: "Detection not found.", statusCode: StatusCodes.Status404NotFound)
            : Ok(detection);
    }
}