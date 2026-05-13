using System.Text.RegularExpressions;
using DataCloak.Abstractions;

namespace DataCloak.Services;

public class PriceUidTransformer : IPriceUidTransformer
{
    private static readonly Regex DateRegex = new(@"\d{8}", RegexOptions.Compiled);
    
    public string TransformPriceUid(string priceUid, string newFundInstrumentId)
    {
        if (string.IsNullOrWhiteSpace(priceUid))
            throw new ArgumentException("priceUid cannot be null or empty");

        var parts = priceUid.Split('-');

        var dateIndex = FindDateIndex(parts);
        if (dateIndex == -1)
            throw new InvalidOperationException($"No date segment found in PriceUid: {priceUid}");

        var date = parts[dateIndex];

        // Preserve suffix if it exists
        var suffix = parts.Length > dateIndex + 1
            ? string.Join("-", parts.Skip(dateIndex + 1))
            : null;

        return suffix == null
            ? $"{newFundInstrumentId}-{date}"
            : $"{newFundInstrumentId}-{date}-{suffix}";
    }

    public string TransformValuationUid(string valuationUid, string newFundInstrumentId)
    {
        if (string.IsNullOrWhiteSpace(valuationUid))
            throw new ArgumentException("valuationUid cannot be null or empty");

        var parts = valuationUid.Split('-');

        var dateIndex = FindDateIndex(parts);
        if (dateIndex == -1)
            throw new InvalidOperationException($"No date segment found in ValuationUid: {valuationUid}");

        var date = parts[dateIndex];

        return $"{newFundInstrumentId}-{date}";
    }
    
    private int FindDateIndex(string[] parts)
    {
        for (int i = 0; i < parts.Length; i++)
        {
            if (DateRegex.IsMatch(parts[i]))
                return i;
        }

        return -1;
    }
}