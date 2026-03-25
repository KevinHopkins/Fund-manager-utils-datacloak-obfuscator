using DataCloak.Models;

namespace DataCloak.Abstractions;

public interface ICloakedDataInserter
{
    Task InsertAllAsync(
        IEnumerable<FundInstrument> funds,
        IEnumerable<Product> products,
        IEnumerable<ValuationPoint> valuations,
        IEnumerable<Price> prices,
        IEnumerable<Trades> trades);
}