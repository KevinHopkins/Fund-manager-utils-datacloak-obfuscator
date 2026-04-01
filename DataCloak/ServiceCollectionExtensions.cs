using DataCloak.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using DataCloak.Models;

namespace DataCloak;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddObfuscation(this IServiceCollection services)
    {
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

        
        services.AddTransient<IDataTransformOrchestrator, DataTransformOrchestrator>();

        return services;
    }
}