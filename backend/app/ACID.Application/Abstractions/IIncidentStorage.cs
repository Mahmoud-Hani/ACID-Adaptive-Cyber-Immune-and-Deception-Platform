using ACID.Application.DTOs.Incidents;

namespace ACID.Application.Abstractions;

public interface IIncidentStorage
{
    IReadOnlyList<IncidentContract> GetAll();
    IncidentContract? GetById(string id);
}