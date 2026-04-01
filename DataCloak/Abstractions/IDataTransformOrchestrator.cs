using DataCloak.Models;

namespace DataCloak.Abstractions;

public interface IDataTransformOrchestrator
{
    TransformationResult TransformAll(RawDataSet input);
}