using DataCloak.Abstractions;

namespace DataCloak.Services;

public class UidMapper : IUidMapper
{
    private readonly IDeterministicHasher _hasher;
    private readonly Dictionary<string, string> _cache = new();

    public UidMapper(IDeterministicHasher hasher)
    {
        _hasher = hasher;
    }
    
    public string Map(string originalUid)
    {
        if (_cache.TryGetValue(originalUid, out var mapped))
            return mapped;

        var newUid = _hasher.GetGuid(originalUid);
        _cache[originalUid] = newUid;

        return newUid;
    }
}