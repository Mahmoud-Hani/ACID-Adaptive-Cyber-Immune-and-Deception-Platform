using ACID.Application.Enums;

namespace ACID.Application.DTOs.Common;

/// <summary>Schema validation result. Errors are keyed by JSON location, e.g. "/destination_port".</summary>
public sealed record ContractValidationResult(ContractTypes ContractType, bool IsValid, Dictionary<string, string[]> Errors);
