using DataCloak.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace DataCloak;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddObfuscation(this IServiceCollection services)
    {
        services.AddSingleton<IDeterministicHasher>(sp =>
            new DeterministicHasher("STATIC-SEED-123"));

        services.AddSingleton<IUidMapper, UidMapper>();

        services.AddScoped<TradeTransformStrategy>();

        services.AddScoped<IDataObfuscationPipeline, DataObfuscationPipeline>();

        return services;
    }
}