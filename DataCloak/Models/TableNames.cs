namespace DataCloak.Models;

public static class Tables
{
    public static readonly Dictionary<string, string> Names = new()
    {
        { "FundInstrument", "fund-instrument" },
        { "Manco", "manco" },
        { "Price", "price" },
        { "ProductFund", "product-fund" },
        { "Product", "product" },
        { "tTradesUk", "trades-uk" },
        { "ValuationPoint", "valuation-point" }
    };
}