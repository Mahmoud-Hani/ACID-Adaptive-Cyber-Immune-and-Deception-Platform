using ACID.Application.DTOs.Events;
using ACID.Application.Enums;

namespace ACID.Application.Abstractions;

public interface IEventStorage
{
    StoreStatus Add(EventContract eventItem);
    EventContract? GetById(string id);
    bool Exists(string eventId);
}