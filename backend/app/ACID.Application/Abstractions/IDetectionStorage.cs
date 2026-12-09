using ACID.Application.DTOs.Detections;
using ACID.Application.Enums;

namespace ACID.Application.Abstractions;

public interface IDetectionStorage
{
    StoreStatus Add(DetectionContract detection);
    DetectionContract? GetById(string id);
}