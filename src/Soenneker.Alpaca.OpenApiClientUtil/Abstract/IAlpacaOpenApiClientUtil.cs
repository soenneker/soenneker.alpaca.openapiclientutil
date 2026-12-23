using Soenneker.Alpaca.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Alpaca.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface IAlpacaOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached Alpaca client.</summary>
    ValueTask<AlpacaOpenApiClient> Get(CancellationToken cancellationToken = default);
}
