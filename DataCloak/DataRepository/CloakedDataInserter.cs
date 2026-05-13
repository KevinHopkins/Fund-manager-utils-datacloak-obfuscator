using DataCloak.Abstractions;
using DataCloak.Models;
using Npgsql;

namespace DataCloak.DataRepository;

public class CloakedDataInserter : ICloakedDataInserter
{
    private readonly NpgsqlConnection _connection;

    public CloakedDataInserter(NpgsqlConnection connection)
    {
        _connection = connection;
    }
    
    public async Task InsertAllAsync(IEnumerable<FundInstrument> funds, 
                                IEnumerable<Product> products,
                                IEnumerable<ValuationPoint> valuations, 
                                IEnumerable<Price> prices,
                                IEnumerable<Trades> trades)
    {
        await using var transaction = await _connection.BeginTransactionAsync();

        var ssncUkMetrohill = "ssnc-uk-metrohill";
        var statestreetGlobalMetrostate = "statestreet-global-metrostate";
        
        try
        {
            await _connection.InsertManyAsync(
                $"\"fund-instrument-{ssncUkMetrohill}\"",
                funds,
                transaction);

            await _connection.InsertManyAsync(
                $"\"product-fund-{ssncUkMetrohill}\"",
                products,
                transaction);

            await _connection.InsertManyAsync(
                $"\"valuation-point-{ssncUkMetrohill}\"",
                valuations,
                transaction);

            await _connection.InsertManyAsync(
                $"\"price-{ssncUkMetrohill}\"",
                prices,
                transaction);

            await _connection.InsertManyAsync(
                $"\"trades-uk-{ssncUkMetrohill}\"",
                trades,
                transaction);

            await transaction.CommitAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            await transaction.RollbackAsync();
            throw;
        }
    }
}