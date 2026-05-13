using DataCloak.Abstractions;
using DataCloak.Models;
using DataCloak.Extensions;
using Npgsql;

namespace DataCloak.DataRepository;

public class CloakedDataInserter : ICloakedDataInserter
{
    private readonly ITargetDbConnectionFactory _connectionFactory;
    private readonly ITargetTableNames _tables;

    public CloakedDataInserter(
        ITargetDbConnectionFactory connectionFactory,
        ITargetTableNames tables)
    {
        _connectionFactory = connectionFactory;
        _tables = tables;
    }
    
    public async Task InsertAllAsync(IEnumerable<FundInstrument> funds, 
                                IEnumerable<Product> products,
                                IEnumerable<ValuationPoint> valuations, 
                                IEnumerable<Price> prices,
                                IEnumerable<Trades> trades)
    {
        await using var connection = _connectionFactory.CreateConnection();

        await connection.OpenAsync();
        
        await using var transaction = await connection.BeginTransactionAsync();
        
        try
        {
            await connection.InsertManyAsync(
                _tables.FundInstrument,
                funds,
                transaction);

            await connection.InsertManyAsync(
                _tables.Product,
                products,
                transaction);

            await connection.InsertManyAsync(
                _tables.ValuationPoint,
                valuations,
                transaction);

            await connection.InsertManyAsync(
                _tables.Price,
                prices,
                transaction);

            await connection.InsertManyAsync(
                _tables.Trades,
                trades,
                transaction);
            
            /*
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

            */
                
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