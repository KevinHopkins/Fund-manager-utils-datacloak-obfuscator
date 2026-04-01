namespace DataCloak.Abstractions;

public interface IValuationUidTransformer
{
    string Transform(string originalValuationUid, string newFundInstrumentUid);
}