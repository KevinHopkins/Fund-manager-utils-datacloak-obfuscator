using DataCloak.Abstractions;
using DataCloak.DataRepository;
using DataCloak.Models;
using DataCloak.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using DataCloak.Configuration;
using DataCloak.Strategies;


namespace DataCloak.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDataCloakServices(this IServiceCollection services, IConfiguration configuration)
    {
        
        services.AddSingleton<IConfiguration>(configuration);
        
        services.AddSingleton<ISourceTableNames>(_ =>
        {
            var bpo = GetRequiredConfig(configuration, "DataCloak:Source:Bpo");
            var org = GetRequiredConfig(configuration, "DataCloak:Source:Org");

            return new SourceTableNames(bpo, org);
        });

        services.AddSingleton<ITargetTableNames>(_ =>
        {
            var bpo = GetRequiredConfig(configuration, "DataCloak:Target:Bpo");
            var org = GetRequiredConfig(configuration, "DataCloak:Target:Org");

            return new TargetTableNames(bpo, org);
        });

        services.AddSingleton<ISourceDbConnectionFactory>(_ =>
        {
            var connectionString = configuration.GetConnectionString("SourceConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Missing connection string: ConnectionStrings:SourceConnection");
            }

            return new SourceDbConnectionFactory(connectionString);
        });

        services.AddSingleton<ITargetDbConnectionFactory>(_ =>
        {
            var connectionString = configuration.GetConnectionString("TargetConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Missing connection string: ConnectionStrings:TargetConnection");
            }

            return new TargetDbConnectionFactory(connectionString);
        });
        
        services.Configure<RawDataOptions>(
            configuration.GetSection("DataCloak:RawData"));
        
        services.AddSingleton<IDeterministicHasher>(sp => new DeterministicHasher("STATIC-SEED-123"));
        services.AddSingleton<ITextObfuscator, DeterministicTextObfuscator>();
        services.AddSingleton<IValuationUidTransformer, ValuationUidTransformer>();
        services.AddSingleton<IPriceUidTransformer, PriceUidTransformer>();
        services.AddSingleton<IUidMapper, UidMapper>();
        
        services.AddTransient<ITransformStrategy<FundInstrument>, FundInstrumentTransformStrategy>();
        services.AddTransient<ITransformStrategy<ValuationPoint>, ValuationPointTransformStrategy>();
        services.AddTransient<ITransformStrategy<Price>, PriceTransformStrategy>();
        services.AddTransient<ITransformStrategy<Product>, ProductTransformStrategy>();
        services.AddTransient<ITransformStrategy<ProductFund>, ProductFundTransformStrategy>();
        services.AddTransient<ITransformStrategy<Trades>, TradeTransformStrategy>();
        services.AddTransient<IRawDataProvider, RawDataProvider>();
        services.AddTransient<ICloakedDataInserter, CloakedDataInserter>();
        services.AddTransient<IDataTransformOrchestrator, DataTransformOrchestrator>();

        return services;
    }
    
    private static string GetRequiredConfig(
        IConfiguration configuration,
        string key)
    {
        var value = configuration[key];

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(
                $"Missing required configuration value: {key}");
        }

        return value;
    }
}