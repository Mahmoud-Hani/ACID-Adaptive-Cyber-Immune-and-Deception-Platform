using ACID.Application.Abstractions;
using ACID.Application.DTOs.Events;
using ACID.Application.Enums;
using System.Collections.Concurrent;

namespace ACID.Infrastructure.Storage.Mock;

public sealed class InMemoryEventStorage : IEventStorage
{
    private readonly ConcurrentDictionary<string, EventContract> _events = new();
    public StoreStatus Add(EventContract eventItem)
    {
        if (_events.TryAdd(eventItem.EventId, eventItem))
            return StoreStatus.Created;

        return _events[eventItem.EventId] == eventItem ? StoreStatus.Duplicate : StoreStatus.Conflict;
    }


    public EventContract? GetById(string id) => _events.TryGetValue(id, out var eventItem) ? eventItem : null;
    public bool Exists(string eventId) => _events.ContainsKey(eventId);
}