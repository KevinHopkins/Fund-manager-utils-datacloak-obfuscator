
using DataCloak.Abstractions;
using DataCloak.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DataCloak
{
    class Program
    {
/*
        private const string LocalConnectionString = 
            "server=localhost;Port=5432;User ID=kevinhopkins;Database=presight;Pooling=true;Connection Lifetime=0";

        private const string DevConnectionString =
            "server=presight.dev.kea.ifdsfs.com;Port=5432;User ID=presight;Password=dahF1vx!;Database=presight;Pooling=true;Connection Lifetime=0";
*/
        
        static async Task Main(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
            
            
            
            Console.WriteLine("Welcome to DataCloak");

            try
            {

                Console.WriteLine();
                
                var services = new ServiceCollection();
                
                services.AddObfuscation(configuration);

                var provider = services.BuildServiceProvider();
                
                Console.WriteLine("Fetching Raw Data from Presight Prod...");
                
                var dataProvider = provider.GetRequiredService<IRawDataProvider>();
                var rawData = await dataProvider.GetRawDataAsync();
                
                
                Console.WriteLine("Obfuscating Raw Data ...");
                
                var orchestrator = provider.GetRequiredService<IDataTransformOrchestrator>();
                var result = orchestrator.TransformAll(rawData);

                Console.Write("UniqueId - FundInstrumenetUid - Currency - Trade BookDateTime - VpDateTime");
                Console.WriteLine();
                
                foreach (var trade in result.Trades)
                {
                    Console.WriteLine($"{trade.UniqueId} - {trade.Header_FundInstrumentUid} - {trade.FinancialInstrument_CurrencyCode} - {trade.Execution_BookDateTime}");

                    var vps = result.ValuationPoints
                        .Where(v => v.FundInstrumentUid == trade.Header_FundInstrumentUid).ToList();

                    foreach (var vp in vps)
                    {
                        Console.WriteLine("List of VPs");
                        Console.WriteLine($" - {vp.VpDateTime}");
                        Console.WriteLine("---------------");
                    }
                    
                }
                
                Console.Write("Do you want to insert the obfuscated data into the database? Y/N: ");
                var insertResponse = Console.ReadLine();
                
                if (string.Equals(insertResponse, "Y", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Inserting obfuscated data ...");
                    
                    var cloakedDataInserter =
                        provider.GetRequiredService<ICloakedDataInserter>();
                
                    await cloakedDataInserter.InsertAllAsync(result.FundInstruments, result.Products, result.ValuationPoints, result.Prices, result.Trades);
                
                    Console.WriteLine("Obfuscated data insert complete!");
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine("Insert skipped. No data was written to the database.");
                }
     
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
    }
}