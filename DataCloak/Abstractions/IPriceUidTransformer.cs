namespace DataCloak.Abstractions;

public interface IPriceUidTransformer
{
    string TransformPriceUid(string priceUid, string newFundInstrumentId);
    string TransformValuationUid(string valuationUid, string newFundInstrumentId);
}