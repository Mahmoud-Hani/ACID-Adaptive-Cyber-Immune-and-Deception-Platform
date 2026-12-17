using ACID.Application.Abstractions;
using ACID.Application.DTOs.Mappings;
using ACID.Application.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ACID.API.Controllers;

[Route("api/v1/mappings")]
[ApiController]
public sealed class MappingsController : ControllerBase
{
    private readonly IContractValidator _contractValidator;

    public MappingsController(IContractValidator contractValidator)
    {
        _contractValidator = contractValidator;
    }

    [HttpPost("validate")]
    [ProducesResponseType(typeof(MappingValidationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<MappingValidationResponse> Validate(MappingContract mapping)
    {
        var validation = _contractValidator.Validate(ContractTypes.Mapping, mapping);
        if (!validation.IsValid)
        {
            return ValidationProblem(new ValidationProblemDetails(
                new Dictionary<string, string[]>(validation.Errors))
            {
                Title = "Mapping does not match contracts/v1/mapping.schema.json."
            });
        }

        return Ok(new MappingValidationResponse(true));
    }
}