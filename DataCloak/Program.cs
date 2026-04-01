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
        private const string bpo = "";
        
        private const string LocalConnectionString = 
            "server=localhost;Port=5432;User ID=kevinhopkins;Database=presight;Pooling=true;Connection Lifetime=0";

        
        static async Task Main(string[] args)
        {
            Console.WriteLine("Welcome to DataCloak");

            try
            {

                await using var conn = new NpgsqlConnection(LocalConnectionString);
                await conn.OpenAsync();

                Console.WriteLine();
                
                Console.WriteLine("Processing ...");
                    
                Console.WriteLine("Inserting data ....");
                
                var services = new ServiceCollection();
                services.AddObfuscation();

                var provider = services.BuildServiceProvider();
                
                var dataProvider = provider.GetRequiredService<IRawDataProvider>();
                var rawData = await dataProvider.GetRawDataAsync();
                
                var orchestrator = provider.GetRequiredService<IDataTransformOrchestrator>();
                var result = orchestrator.TransformAll(rawData);

                var cloakedDataInserter = new CloakedDataInserter(conn);
                
                await cloakedDataInserter.InsertAllAsync(result.FundInstruments, result.Products, result.ValuationPoints, result.Prices, result.Trades);
                
                Console.WriteLine("Sanitized data insert complete!");
                
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
    }
}