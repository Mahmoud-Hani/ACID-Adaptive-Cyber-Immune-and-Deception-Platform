using ACID.Application.Abstractions;
using ACID.Application.DTOs.Common;
using ACID.Application.DTOs.Events;
using ACID.Application.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ACID.API.Controllers;

[Route("api/v1/events")]
[ApiController]
public sealed class EventsController : ControllerBase
{
    private readonly IContractValidator _contractValidator;
    private readonly IEventStorage _eventStorage;
    public EventsController(IContractValidator contractValidator, IEventStorage eventStorage)
    {
        _contractValidator = contractValidator;
        _eventStorage = eventStorage;
    }

    [HttpPost]
    [ProducesResponseType(typeof(IngestionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(IngestionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public ActionResult<IngestionResponse> Create(EventContract eventContract)
    {
        var validation = _contractValidator.Validate(ContractTypes.Event, eventContract);
        if (!validation.IsValid)
        {
            return ValidationProblem(new ValidationProblemDetails(
                new Dictionary<string, string[]>(validation.Errors))
            {
                Title = "Event does not match contracts/v1/event.schema.json."
            });
        }
        return _eventStorage.Add(eventContract) switch
        {
            StoreStatus.Created => CreatedAtAction(
                nameof(GetById),
                new { eventId = eventContract.EventId },
                new IngestionResponse(eventContract.EventId, "created")),

            StoreStatus.Duplicate => Ok(new IngestionResponse(eventContract.EventId, "duplicate")),

            _ => Problem(
                title: "An event with this event_id already exists with different content.",
                statusCode: StatusCodes.Status409Conflict)
        };
    }

    [HttpGet("{eventId}")]
    [ProducesResponseType(typeof(EventContract), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<EventContract> GetById(string eventId)
    {
        var eventContract = _eventStorage.GetById(eventId);
        return eventContract is null
            ? Problem(title: "Event not found.", statusCode: StatusCodes.Status404NotFound)
            : Ok(eventContract);
    }
}