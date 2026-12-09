namespace ACID.Application.Enums;

public enum StoreStatus
{
    Created,    // new ID
    Duplicate,  // same ID, same content (replay)
    Conflict    // same ID, different content
}