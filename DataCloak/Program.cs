using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Bogus;
using CsvHelper;
using Dapper;
using DataCloak.Abstractions;
using DataCloak.DataRepository;
using DataCloak.Models;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace DataCloak
{
    class Program
    {
        private const string bpo = "statestreet-global";
        private const string org = "pem";
        
        private const string LocalConnectionString = 
            "server=localhost;Port=5432;User ID=kevinhopkins;Database=presight;Pooling=true;Connection Lifetime=0";

        private const string DevConnectionString =
            "server=presight.dev.kea.ifdsfs.com;Port=5432;User ID=presight;Password=dahF1vx!;Database=presight;Pooling=true;Connection Lifetime=0";

        
        static async Task Main(string[] args)
        {
            Console.WriteLine("Welcome to DataCloak");

            try
            {

                await using var conn = new NpgsqlConnection(LocalConnectionString);
                await conn.OpenAsync();

                Console.WriteLine();
                
                var services = new ServiceCollection();
                services.AddObfuscation();

                var provider = services.BuildServiceProvider();
                
                Console.WriteLine("Fetching Raw Data from Presight Prod...");
                
                var dataProvider = provider.GetRequiredService<IRawDataProvider>();
                var rawData = await dataProvider.GetRawDataAsync();
                
                Console.WriteLine("Obfuscating Raw Data ...");
                
                var orchestrator = provider.GetRequiredService<IDataTransformOrchestrator>();
                var result = orchestrator.TransformAll(rawData);

                Console.WriteLine("Inserting obfuscated data ...");
                
                var cloakedDataInserter = new CloakedDataInserter(conn);
                
                await cloakedDataInserter.InsertAllAsync(result.FundInstruments, result.Products, result.ValuationPoints, result.Prices, result.Trades);
                
                Console.WriteLine("Obfuscated data insert complete!");
                
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
    }
}