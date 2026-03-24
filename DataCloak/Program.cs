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
        private const string bpo = "";
        
        private const string DevConnectionString =
            "server=presight.dev.kea.ifdsfs.com;Port=5432;User ID=presight;Password=dahF1vx!;Database=presight;Pooling=true;Connection Lifetime=0";

        private const string ProdConnectionString =
            "server=presight.prod.kea.ifdsfs.com;Port=5432;User ID=presight;Password=H_4v7Qxega-Iiq3Rqbra;Database=presight;Pooling=true;Connection Lifetime=0";

        static async Task Main(string[] args)
        {
            Console.WriteLine("Welcome to DataCloak");

            try
            {
                await using var conn = new NpgsqlConnection(ProdConnectionString);
                await conn.OpenAsync();

                var faker = new Faker();

                bool exportSql = true; // set false for CSV

                // --- Step 1: Sample trades-uk ---

                var trades = (await conn.QueryAsync<Trades>(
                    @"SELECT * FROM public.""trades-uk-statestreet-global-pem"" 
                    ORDER BY ""Execution_TradeDateTime"" DESC                  
                    LIMIT @Limit",
                    new { Limit = 1  })).ToList();

                Console.WriteLine($"Number of trades: {trades.Count}");
                
                /*
                 
                Console.WriteLine($"Number of trades: {trades.Count}");
                Console.WriteLine($"UniqueID = {trades[0].UniqueId}");
                Console.WriteLine($"Header_UniqueId = {trades[0].Header_UniqueId}");
                Console.WriteLine($"Header_UpdatedDateTime = {trades[0].Header_UpdatedDateTime}");
                Console.WriteLine($"Header_CreationDateTime = {trades[0].Header_CreationDateTime}");
                Console.WriteLine($"Header_FundInstrumentUid = {trades[0].Header_FundInstrumentUid}");
                Console.WriteLine($"Header_LOBSystem = {trades[0].Header_LOBSystem}");
                Console.WriteLine($"Header_BookVpUid = {trades[0].Header_BookVpUid}");
                Console.WriteLine($"Header_CancelBookVpUid = {trades[0].Header_CancelBookVpUid}");
                Console.WriteLine($"Header_DefaultValuationPriceType = {trades[0].Header_DefaultValuationPriceType}");
                Console.WriteLine($"Header_DefaultValuationPriceUid = {trades[0].Header_DefaultValuationPriceUid}");
                Console.WriteLine($"Header_ProductUid = {trades[0].Header_ProductUid}");
                Console.WriteLine($"Header_ActionDateTime = {trades[0].Header_ActionDateTime}");

                Console.WriteLine($"AccountServicer_AccountServicerBicXorId = {trades[0].AccountServicer_AccountServicerBicXorId}");
                Console.WriteLine($"Order_OrderType = {trades[0].Order_OrderType}");
                Console.WriteLine($"Order_OriginType_Code = {trades[0].Order_OriginType_Code}");
                Console.WriteLine($"Order_OriginType_Value = {trades[0].Order_OriginType_Value}");
                Console.WriteLine($"Order_OrderReference = {trades[0].Order_OrderReference}");
                Console.WriteLine($"Order_TransactionType_Code = {trades[0].Order_TransactionType_Code}");
                Console.WriteLine($"Order_TransactionType_Value = {trades[0].Order_TransactionType_Value}");
                Console.WriteLine($"Order_SaleOrRepurchase = {trades[0].Order_SaleOrRepurchase}");
                Console.WriteLine($"Order_ExpectedSettlementDateTime = {trades[0].Order_ExpectedSettlementDateTime}");

                Console.WriteLine($"Execution_LegId = {trades[0].Execution_LegId}");
                Console.WriteLine($"Execution_Price = {trades[0].Execution_Price}");
                Console.WriteLine($"Execution_PriceType_Code = {trades[0].Execution_PriceType_Code}");
                Console.WriteLine($"Execution_PriceType_Value = {trades[0].Execution_PriceType_Value}");
                Console.WriteLine($"Execution_BookDateTime = {trades[0].Execution_BookDateTime}");
                Console.WriteLine($"Execution_DealReference = {trades[0].Execution_DealReference}");
                Console.WriteLine($"Execution_PriceDateTime = {trades[0].Execution_PriceDateTime}");
                Console.WriteLine($"Execution_TradeDateTime = {trades[0].Execution_TradeDateTime}");
                Console.WriteLine($"Execution_SettlementAmount = {trades[0].Execution_SettlementAmount}");
                Console.WriteLine($"Execution_CashSettlementDate = {trades[0].Execution_CashSettlementDate}");
                Console.WriteLine($"Execution_InSpecie = {trades[0].Execution_InSpecie}");
                Console.WriteLine($"Execution_CumDividendIndicator = {trades[0].Execution_CumDividendIndicator}");

                Console.WriteLine($"OrderStatus_Priced = {trades[0].OrderStatus_Priced}");
                Console.WriteLine($"OrderStatus_Status = {trades[0].OrderStatus_Status}");
                Console.WriteLine($"OrderStatus_Settled = {trades[0].OrderStatus_Settled}");
                Console.WriteLine($"OrderStatus_Executed = {trades[0].OrderStatus_Executed}");
                Console.WriteLine($"OrderStatus_Failed = {trades[0].OrderStatus_Failed}");
                Console.WriteLine($"OrderStatus_Cancelled = {trades[0].OrderStatus_Cancelled}");
                Console.WriteLine($"OrderStatus_Accepted = {trades[0].OrderStatus_Accepted}");

                Console.WriteLine($"InvestmentAccount_AccountId = {trades[0].InvestmentAccount_AccountId}");
                Console.WriteLine(
                    $"InvestmentAccount_AccountServicer_AccountServicerBicXorId = {trades[0].InvestmentAccount_AccountServicer_AccountServicerBicXorId}");

                Console.WriteLine($"FinancialInstrument_LegId = {trades[0].FinancialInstrument_LegId}");
                Console.WriteLine($"FinancialInstrument_NetAmount = {trades[0].FinancialInstrument_NetAmount}");
                Console.WriteLine($"FinancialInstrument_GrossAmount = {trades[0].FinancialInstrument_GrossAmount}");
                Console.WriteLine($"FinancialInstrument_UnitsNumber = {trades[0].FinancialInstrument_UnitsNumber}");
                Console.WriteLine($"FinancialInstrument_UnitsOrCash = {trades[0].FinancialInstrument_UnitsOrCash}");
                Console.WriteLine($"FinancialInstrument_CurrencyCode = {trades[0].FinancialInstrument_CurrencyCode}");
                Console.WriteLine(
                    $"FinancialInstrument_FundInstrumentId = {trades[0].FinancialInstrument_FundInstrumentId}");
                Console.WriteLine(
                    $"FinancialInstrument_EstimatedNetAmount = {trades[0].FinancialInstrument_EstimatedNetAmount}");
                Console.WriteLine(
                    $"FinancialInstrument_EstimatedGrossAmount = {trades[0].FinancialInstrument_EstimatedGrossAmount}");
                Console.WriteLine(
                    $"FinancialInstrument_EstimatedUnitsNumber = {trades[0].FinancialInstrument_EstimatedUnitsNumber}");

                Console.WriteLine(
                    $"RelatedParty_Distributor_RelatedPartyId = {trades[0].RelatedParty_Distributor_RelatedPartyId}");

                Console.WriteLine(
                    $"OrderCancellation_CreationDateTime = {trades[0].OrderCancellation_CreationDateTime}");
                Console.WriteLine(
                    $"OrderCancellation_TradeCancelledDateTime = {trades[0].OrderCancellation_TradeCancelledDateTime}");
                Console.WriteLine(
                    $"OrderCancellation_BookCancelledDateTime = {trades[0].OrderCancellation_BookCancelledDateTime}");
                Console.WriteLine(
                    $"OrderCancellation_PriceCancelledDateTime = {trades[0].OrderCancellation_PriceCancelledDateTime}");
                Console.WriteLine($"OrderCancellation_CancelledPrice = {trades[0].OrderCancellation_CancelledPrice}");
                Console.WriteLine(
                    $"OrderCancellation_CancelledPriceType_Code = {trades[0].OrderCancellation_CancelledPriceType_Code}");
                Console.WriteLine(
                    $"OrderCancellation_CancelledPriceType_Value = {trades[0].OrderCancellation_CancelledPriceType_Value}");
                Console.WriteLine(
                    $"OrderCancellation_CumDividendIndicator = {trades[0].OrderCancellation_CumDividendIndicator}");
                Console.WriteLine(
                    $"OrderCancellation_CancelMonUnpriced = {trades[0].OrderCancellation_CancelMonUnpriced}");

                */
                
                // --- Step 2: Pull related valuation-point ---
                
                var valuationUids = trades.Select(t => t.Header_BookVpUid).ToList();
                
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

                var valuations = conn.Query<ValuationPoint>(sql, parameters).ToList();

                Console.WriteLine($"Pulled {valuations.Count} valuations.");
                
                // --- Step 3: Pull related prices ---
                
                var priceUids = valuations.Select(v => v.ValuationUid).Distinct().ToList();
                var prices = conn.Query<Price>(
                    @"SELECT * FROM ""price-statestreet-global-pem"" WHERE ""ValuationUid"" = ANY(@uids)",
                    new { uids = priceUids }).ToList();

                Console.WriteLine($"Pulled {prices.Count} prices.");
                
                // --- Step 4: Pull related fund-instruments ---
                
                var fundUids = valuations.Select(v => v.FundInstrumentUid)
                    .Concat(trades.Select(t => t.Header_FundInstrumentUid))
                    .Distinct().ToList();

                var funds = conn.Query<FundInstrument>(
                    @"SELECT * FROM ""fund-instrument-statestreet-global-pem"" WHERE ""FundInstrumentUid"" = ANY(@uids)",
                    new { uids = fundUids }).ToList();

                Console.WriteLine($"Pulled {funds.Count} fund-instruments.");
                
                // --- Step 5: Pull related products ---
                
                var productUids = trades.Select(t => t.Header_ProductUid).Distinct().ToList();
                
                var products = conn.Query<Product>(
                    @"SELECT * FROM ""product-fund-statestreet-global-pem"" WHERE ""ProductUid"" = ANY(@uids)",
                    new { uids = productUids }).ToList();

                Console.WriteLine($"Pulled {products.Count} products.");
                
                Console.WriteLine();
                
                Console.WriteLine("Processing ...");
                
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
                    trade.Header_BookVpUid = valuationUidMap.GetValueOrDefault(trade.Header_BookVpUid, null);
                    trade.Header_CancelBookVpUid = valuationUidMap.GetValueOrDefault(trade.Header_CancelBookVpUid, null);
                    trade.Header_FundInstrumentUid = fundUidMap.GetValueOrDefault(trade.Header_FundInstrumentUid, null);
                    trade.Header_ProductUid = productUidMap.GetValueOrDefault(trade.Header_ProductUid, null);
                }
                    
                Console.WriteLine("Exporting data ....");
                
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