using System.Collections.Concurrent;
using System.Text.Json;
using ACID.Application.Abstractions;
using ACID.Application.DTOs.Common;
using ACID.Application.Enums;
using Json.Schema;

namespace ACID.Infrastructure.Validation;

/// <summary>Validates payloads with the JSON Schemas copied from contracts/v1. Each schema is loaded once.</summary>
public sealed class ContractValidator : IContractValidator
{
    private static readonly JsonSerializerOptions SnakeCase = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    private static readonly EvaluationOptions Options = new()
    {
        OutputFormat = OutputFormat.List,
        RequireFormatValidation = true
    };

    private readonly string _contractsDirectory =
        Path.Combine(AppContext.BaseDirectory, "contracts", "v1");

    private readonly ConcurrentDictionary<ContractTypes, JsonSchema> _schemas = new();

    public ContractValidationResult Validate<T>(ContractTypes contractType, T payload)
    {
        var schema = _schemas.GetOrAdd(contractType, LoadSchema);
        var json = JsonSerializer.SerializeToElement(payload, SnakeCase);

        var result = schema.Evaluate(json, Options);
        if (result.IsValid)
        {
            return new ContractValidationResult(contractType, true, new Dictionary<string, string[]>());
        }

        var errors = new[] { result }
            .Concat(result.Details ?? [])
            .Where(detail => detail.Errors is { Count: > 0 })
            .GroupBy(detail => detail.InstanceLocation.ToString())
            .ToDictionary(
                group => string.IsNullOrEmpty(group.Key) ? "/" : group.Key,
                group => group.SelectMany(detail => detail.Errors!.Values).Distinct().ToArray());

        return new ContractValidationResult(contractType, false, errors);
    }

    // ContractTypes.Event -> contracts/v1/event.schema.json (lowercase, so it also works on Linux).
    private JsonSchema LoadSchema(ContractTypes contractType)
    {
        var path = Path.Combine(_contractsDirectory, $"{contractType.ToString().ToLowerInvariant()}.schema.json");
        if (!File.Exists(path))
        {
            throw new InvalidOperationException($"Contract schema not found: {path}");
        }

        return JsonSchema.FromFile(path);
    }
}
