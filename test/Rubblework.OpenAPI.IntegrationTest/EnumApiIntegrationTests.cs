using System.Net;
using Shouldly;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Rubblework.OpenAPI.IntegrationTest;

public sealed class EnumApiIntegrationTests : IClassFixture<WireMockFixture>
{
    private readonly WireMockFixture _fixture;
    private readonly EnumApiClient _client;

    public EnumApiIntegrationTests(WireMockFixture fixture)
    {
        _fixture = fixture;
        _fixture.Reset();
        _client = new EnumApiClient(_fixture.CreateClient());
    }

    [Fact]
    public async Task StringEnum_ShouldRoundTripItsOpenApiWireValue()
    {
        _fixture
            .Server.Given(Request.Create().WithPath("/status").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBody("""{"status":"in-progress"}""")
            );

        var response = await _client.getStatus(TestContext.Current.CancellationToken);

        response.status.ShouldBe(EnumApiClient_getStatus_200_Response_status.in_progress);
    }
}
