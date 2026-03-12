using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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

                var trades = (await conn.QueryAsync<Trades>(
                    @"SELECT * FROM public.""trades-uk-ssnc-uk-cti"" 
                      LIMIT @Limit",
                    new { Limit = 100 })).ToList();

                Console.WriteLine($"Number of trades: {trades.Count}");
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
    }
}