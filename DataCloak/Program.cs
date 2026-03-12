using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Bogus;
using CsvHelper;
using Dapper;
using Npgsql;
using DataCloak.Models;

namespace DataCloak
{
    class Program
    {
        private const string DevConnectionString = "server=presight.dev.kea.ifdsfs.com;Port=5432;User ID=presight;Password=dahF1vx!;Database=presight;Pooling=true;Connection Lifetime=0";

        static async Task Main(string[] args)
        {
            Console.WriteLine("Welcome to DataCloak");

            try
            {
                await using var conn = new NpgsqlConnection(DevConnectionString);
                await conn.OpenAsync();
                
                var faker = new Faker();
                
                bool exportSql = true; // set false for CSV

                // --- Step 1: Sample trades-uk ---
                
                var trades = (await conn.QueryAsync<Trades>(
                    @"SELECT * FROM public.""trades-uk-ssnc-uk-cti"" 
                      LIMIT @Limit",
                    new { Limit = 100 })).ToList();

                Console.WriteLine($"Number of trades: {trades.Count}");
                
                // --- Step 2: Pull related valuation-point ---
                
                var valuationUids = trades.Select(t => t.HeaderBookVpUid)
                    .Concat(trades.Select(t => t.HeaderCancelBookVpUid))
                    .Distinct().ToList();
                
                var valuations = conn.Query<ValuationPoint>(
                    "SELECT * FROM valuation_point WHERE ValuationUid = ANY(@uids)",
                    new { uids = valuationUids }).ToList();
                
                Console.WriteLine($"Pulled {valuations.Count} valuations.");
                
                // --- Step 3: Pull related prices ---
                
                var priceUids = valuations.Select(v => v.ValuationUid).Distinct().ToList();
                var prices = conn.Query<Price>(
                    "SELECT * FROM price WHERE ValuationUid = ANY(@uids)",
                    new { uids = priceUids }).ToList();

                Console.WriteLine($"Pulled {prices.Count} prices.");
                
                // --- Step 4: Pull related fund-instruments ---
                
                var fundUids = valuations.Select(v => v.FundInstrumentUid)
                    .Concat(trades.Select(t => t.HeaderFundInstrumentUid))
                    .Distinct().ToList();

                var funds = conn.Query<FundInstrument>(
                    "SELECT * FROM fund_instrument WHERE FundInstrumentUid = ANY(@uids)",
                    new { uids = fundUids }).ToList();

                Console.WriteLine($"Pulled {funds.Count} fund-instruments.");
                
                // --- Step 5: Pull related products ---
                
                var productUids = trades.Select(t => t.HeaderProductUid).Distinct().ToList();
                var products = conn.Query<Product>(
                    "SELECT * FROM product WHERE ProductUid = ANY(@uids)",
                    new { uids = productUids }).ToList();

                Console.WriteLine($"Pulled {products.Count} products.");
                
                // --- Step 6: Create UID mapping ---
                
                var tradeUidMap = trades.ToDictionary(t => t.UniqueId, t => Guid.NewGuid().ToString());
                var valuationUidMap = valuations.ToDictionary(v => v.ValuationUid, v => Guid.NewGuid().ToString());
                var priceUidMap = prices.ToDictionary(p => p.PriceUid, p => Guid.NewGuid().ToString());
                var fundUidMap = funds.ToDictionary(f => f.FundInstrumentUid, f => Guid.NewGuid().ToString());
                var productUidMap = products.ToDictionary(p => p.ProductUid, p => Guid.NewGuid().ToString());
                
                // --- Step 7: Apply masking and UID remapping ---
                
                foreach (var fund in funds)
                {
                    fund.FundInstrumentUid = fundUidMap[fund.FundInstrumentUid];
                    fund.FundInstrumentName = faker.Company.CompanyName();
                    fund.FundDescription = faker.Lorem.Sentence();
                    fund.LegalEntityName = faker.Company.CompanyName();
                }
                
                foreach (var product in products)
                {
                    product.ProductUid = productUidMap[product.ProductUid];
                    product.ProductCode = faker.Random.AlphaNumeric(10);
                    product.ProductName = faker.Commerce.ProductName();
                    product.ProductShortName = faker.Random.Word();
                    product.SponsorName = faker.Company.CompanyName();
                }
                
                foreach (var valuation in valuations)
                {
                    valuation.ValuationUid = valuationUidMap[valuation.ValuationUid];
                    valuation.FundInstrumentUid = fundUidMap[valuation.FundInstrumentUid];
                }

                foreach (var price in prices)
                {
                    price.PriceUid = priceUidMap[price.PriceUid];
                    price.ValuationUid = valuationUidMap[price.ValuationUid];
                }

                foreach (var trade in trades)
                {
                    trade.UniqueId = tradeUidMap[trade.UniqueId];
                    trade.HeaderBookVpUid = valuationUidMap.GetValueOrDefault(trade.HeaderBookVpUid, null);
                    trade.HeaderCancelBookVpUid = valuationUidMap.GetValueOrDefault(trade.HeaderCancelBookVpUid, null);
                    trade.HeaderFundInstrumentUid = fundUidMap.GetValueOrDefault(trade.HeaderFundInstrumentUid, null);
                    trade.HeaderProductUid = productUidMap.GetValueOrDefault(trade.HeaderProductUid, null);
                }

                if (exportSql)
                {
                    ExportSql("funds.sql", funds);
                    ExportSql("products.sql", products);
                    ExportSql("valuations.sql", valuations);
                    ExportSql("prices.sql", prices);
                    ExportSql("trades.sql", trades);
                }
                else
                {
                    WriteCsv("funds.csv", funds);
                    WriteCsv("products.csv", products);
                    WriteCsv("valuations.csv", valuations);
                    WriteCsv("prices.csv", prices);
                    WriteCsv("trades.csv", trades);
                }

                Console.WriteLine("Sanitized data export complete!");
                
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
        
        static void WriteCsv<T>(string fileName, List<T> data)
        {
            using var writer = new StreamWriter(fileName);
            using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
            csv.WriteRecords(data);
        }
        
        static void ExportSql<T>(string fileName, List<T> data)
        {
            using var writer = new StreamWriter(fileName);
            foreach (var row in data)
            {
                var props = typeof(T).GetProperties();
                var columns = string.Join(",", props.Select(p => p.Name));
                var values = string.Join(",", props.Select(p =>
                {
                    var val = p.GetValue(row);
                    return val == null ? "NULL" : $"'{val.ToString().Replace("'", "''")}'";
                }));
                writer.WriteLine($"INSERT INTO {typeof(T).Name.ToLower()} ({columns}) VALUES ({values});");
            }
        }
    }
}