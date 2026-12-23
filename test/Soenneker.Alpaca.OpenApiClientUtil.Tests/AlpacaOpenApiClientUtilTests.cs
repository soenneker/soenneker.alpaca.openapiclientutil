using Soenneker.Alpaca.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Alpaca.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class AlpacaOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IAlpacaOpenApiClientUtil _openapiclientutil;

    public AlpacaOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IAlpacaOpenApiClientUtil>(true);
    }

    [Test]
    public void Default()
    {

    }
}
