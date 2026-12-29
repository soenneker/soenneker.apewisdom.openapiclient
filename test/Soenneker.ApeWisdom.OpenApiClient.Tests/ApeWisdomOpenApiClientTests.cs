using System.Threading.Tasks;
using System.Text.Json;
using Microsoft.Kiota.Serialization.Json;
using Soenneker.ApeWisdom.OpenApiClient.Models;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.ApeWisdom.OpenApiClient.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class ApeWisdomOpenApiClientTests : HostedUnitTest
{
    public ApeWisdomOpenApiClientTests(Host host) : base(host)
    {
    }

    [Test]
    public async Task ReadsRankingsWithMissingHistory()
    {
        var json = JsonElement.Parse("""{"current_page":1,"results":[{"ticker":"ABC","mentions":23,"rank_24h_ago":null}]}""");
        var page = new JsonParseNode(json).GetObjectValue(RankingPage.CreateFromDiscriminatorValue);
        await Assert.That(page?.Results?[0].Ticker).IsEqualTo("ABC");
        await Assert.That(page?.Results?[0].Mentions).IsEqualTo(23);
    }
}
