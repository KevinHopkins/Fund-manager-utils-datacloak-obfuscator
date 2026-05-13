using DataCloak.Abstractions;

namespace DataCloak.Configuration;

public class TableNames : ITableNames
{
    public string Trades { get; }
    public string ValuationPoint { get; }
    public string Price { get; }
    public string FundInstrument { get; }
    public string Product { get; }
    public string Manco { get; }

    public TableNames(string bpo, string org)
    {
        Trades = $@"public.""trades-uk-{bpo}-{org}""";
        ValuationPoint = $@"public.""valuation-point-{bpo}-{org}""";
        Price = $@"public.""price-{bpo}-{org}""";
        FundInstrument = $@"public.""fund-instrument-{bpo}-{org}""";
        Product = $@"public.""product-fund-{bpo}-{org}""";
        Manco = $@"public.""manco-{bpo}-{org}""";
    }
    

}