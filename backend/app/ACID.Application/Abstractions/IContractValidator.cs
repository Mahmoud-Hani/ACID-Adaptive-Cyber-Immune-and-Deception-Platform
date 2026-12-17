using ACID.Application.DTOs.Common;
using ACID.Application.Enums;

namespace ACID.Application.Abstractions;

/// <summary>Validates a payload against its JSON Schema in contracts/v1.</summary>
public interface IContractValidator
{
    ContractValidationResult Validate<T>(ContractTypes contractType, T payload);
}
