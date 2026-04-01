using DataCloak.Models;

namespace DataCloak.Abstractions;

public interface IRawDataProvider
{
    Task<RawDataSet> GetRawDataAsync();
}