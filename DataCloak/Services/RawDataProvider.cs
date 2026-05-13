using Dapper;
using DataCloak.Abstractions;
using DataCloak.Models;
using Npgsql;

namespace DataCloak.Services;

public class RawDataProvider : IRawDataProvider
{
    
    private readonly ISourceDbConnectionFactory _connectionFactory;
    private readonly ISourceTableNames _tables;
    
    public RawDataProvider(
        ISourceDbConnectionFactory connectionFactory,
        ISourceTableNames tables)
    {
        _connectionFactory = connectionFactory;
        _tables = tables;
    }
    
    
    public async Task<RawDataSet> GetRawDataAsync()
    {
        try
        {
            await using var conn = _connectionFactory.CreateConnection();
            
            await conn.OpenAsync();
            

            // --- Step 1: Sample trades-uk ---
            

            var currencies = new[] { "USD", "GBP", "SEK", "NZD" };

            var trades = (await conn.QueryAsync<Trades>(
                @"SELECT sub.*
      FROM (
          SELECT
              t.*,
              f.""IsoCurrency"",
              ROW_NUMBER() OVER (
                  PARTITION BY f.""IsoCurrency""
                  ORDER BY t.""Execution_TradeDateTime"" DESC
              ) AS rn
          FROM public.""trades-uk-statestreet-global-pem"" t
          INNER JOIN public.""fund-instrument-statestreet-global-pem"" f
              ON t.""Header_FundInstrumentUid"" = f.""FundInstrumentUid""
          WHERE f.""IsoCurrency"" = ANY(@Currencies)
      ) sub
      WHERE sub.rn <= 2
      ORDER BY sub.""Execution_TradeDateTime"" DESC",
                new { Currencies = currencies }
            )).ToList();
            
            /*
            var trades = (await conn.QueryAsync<Trades>(
                @"SELECT t.*
      FROM public.""trades-uk-statestreet-global-pem"" t
      INNER JOIN public.""fund-instrument-statestreet-global-pem"" f
          ON t.""Header_FundInstrumentUid"" = f.""FundInstrumentUid""
      WHERE f.""IsoCurrency"" = 'SEK'
      ORDER BY t.""Execution_TradeDateTime"" DESC
      LIMIT @Limit",
                new { Limit = 10 }
            )).ToList();
            
            
            var trades = (await conn.QueryAsync<Trades>(
                @"SELECT * FROM public.""trades-uk-statestreet-global-pem"" 
                    ORDER BY ""Execution_TradeDateTime"" DESC                  
                    LIMIT @Limit",
                new { Limit = 1  })).ToList();
            */
            // --- Step 2: Pull related valuation-point ---
                
            var valuationUids = trades.Select(t => t.Header_BookVpUid)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();
                
            var sql = @"SELECT * 
                            FROM public.""valuation-point-statestreet-global-pem""
                            WHERE ";

            var conditions = new List<string>();
            var parameters = new DynamicParameters();

            for (int i = 0; i < valuationUids.Count; i++)
            {
                var paramName = $"@uid{i}";
                conditions.Add($@"""ValuationUid"" LIKE {paramName}");
                parameters.Add(paramName, $"%{valuationUids[i]}%");
            }

            sql += string.Join(" OR ", conditions);
            sql += @" ORDER BY ""VpDateTime"" DESC";

            var valuationPoints = conn.Query<ValuationPoint>(sql, parameters).ToList();

            // --- Step 3: Pull related prices ---
                
            var priceUids = valuationPoints.Select(v => v.ValuationUid).Distinct().ToList();
            var prices = conn.Query<Price>(
                @"SELECT * FROM ""price-statestreet-global-pem"" WHERE ""ValuationUid"" = ANY(@uids)",
                new { uids = priceUids }).ToList();
            
            // --- Step 4: Pull related fund-instruments ---
                
            var fundUids = valuationPoints.Select(v => v.FundInstrumentUid)
                .Concat(trades.Select(t => t.Header_FundInstrumentUid))
                .Distinct().ToList();

            var fundInstruments = conn.Query<FundInstrument>(
                @"SELECT * FROM ""fund-instrument-statestreet-global-pem"" WHERE ""FundInstrumentUid"" = ANY(@uids)",
                new { uids = fundUids }).ToList();
            
            // --- Step 5: Pull related products ---
                
            var productUids = trades.Select(t => t.Header_ProductUid).Distinct().ToList();
                
            var products = conn.Query<Product>(
                @"SELECT * FROM ""product-fund-statestreet-global-pem"" WHERE ""ProductUid"" = ANY(@uids)",
                new { uids = productUids }).ToList();

            return new RawDataSet()
            {
                FundInstruments = fundInstruments,
                Products = products,
                ValuationPoints = valuationPoints,
                Prices = prices,
                //ProductFunds = productFunds,
                Trades = trades
            };

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}