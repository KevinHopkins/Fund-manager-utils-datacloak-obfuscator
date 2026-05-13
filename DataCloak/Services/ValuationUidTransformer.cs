using DataCloak.Abstractions;

namespace DataCloak.Services;

public class ValuationUidTransformer : IValuationUidTransformer
{
    public string Transform(string originalValuationUid, string newFundInstrumentUid)
    {
        if (string.IsNullOrWhiteSpace(originalValuationUid))
            return originalValuationUid;

        if (string.IsNullOrWhiteSpace(newFundInstrumentUid))
            throw new ArgumentException("New fund instrument UID cannot be null", nameof(newFundInstrumentUid));

        var lastDashIndex = originalValuationUid.LastIndexOf('-');

        if (lastDashIndex < 0 || lastDashIndex == originalValuationUid.Length - 1)
            throw new FormatException($"Invalid ValuationUid format: {originalValuationUid}");

        var datePart = originalValuationUid[(lastDashIndex + 1)..];

        return $"{newFundInstrumentUid}-{datePart}";
    }
}