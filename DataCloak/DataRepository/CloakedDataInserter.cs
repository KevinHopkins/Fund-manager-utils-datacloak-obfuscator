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

        try
        {
            await _connection.InsertManyAsync(
                "\"fund-instrument-statestreet-global-pem\"",
                funds,
                transaction);

            await _connection.InsertManyAsync(
                "\"product-fund-statestreet-global-pem\"",
                products,
                transaction);

            await _connection.InsertManyAsync(
                "\"valuation-point-statestreet-global-pem\"",
                valuations,
                transaction);

            await _connection.InsertManyAsync(
                "\"price-statestreet-global-pem\"",
                prices,
                transaction);

            await _connection.InsertManyAsync(
                "\"trades-uk-statestreet-global-pem\"",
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