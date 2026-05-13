namespace DataCloak.Models;

#nullable disable
public class RawDataSet
{
    public IReadOnlyCollection<FundInstrument> FundInstruments { get; init; }
    public IReadOnlyCollection<Product> Products { get; init; }
    public IReadOnlyCollection<ValuationPoint> ValuationPoints { get; init; }
    public IReadOnlyCollection<Price> Prices { get; init; }
    public IReadOnlyCollection<ProductFund> ProductFunds { get; init; }
    public IReadOnlyCollection<Trades> Trades { get; init; }
}