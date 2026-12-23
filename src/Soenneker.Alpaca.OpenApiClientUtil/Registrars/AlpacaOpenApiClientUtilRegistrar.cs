using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.Alpaca.HttpClients.Registrars;
using Soenneker.Alpaca.OpenApiClientUtil.Abstract;

namespace Soenneker.Alpaca.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class AlpacaOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="AlpacaOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddAlpacaOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddAlpacaOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IAlpacaOpenApiClientUtil, AlpacaOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="AlpacaOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddAlpacaOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddAlpacaOpenApiHttpClientAsSingleton()
                .TryAddScoped<IAlpacaOpenApiClientUtil, AlpacaOpenApiClientUtil>();

        return services;
    }
}
