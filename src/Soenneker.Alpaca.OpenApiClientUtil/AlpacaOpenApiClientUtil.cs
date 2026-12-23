using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Alpaca.HttpClients.Abstract;
using Soenneker.Alpaca.OpenApiClientUtil.Abstract;
using Soenneker.Alpaca.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Alpaca.OpenApiClientUtil;

public sealed class AlpacaOpenApiClientUtil : IAlpacaOpenApiClientUtil
{
    private readonly AsyncSingleton<AlpacaOpenApiClient> _client;

    public AlpacaOpenApiClientUtil(IAlpacaOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<AlpacaOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new AlpacaOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<AlpacaOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
