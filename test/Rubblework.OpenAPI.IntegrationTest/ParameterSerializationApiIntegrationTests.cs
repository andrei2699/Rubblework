using System.Net;
using Shouldly;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Rubblework.OpenAPI.IntegrationTest;

public sealed class ParameterSerializationApiIntegrationTests : IClassFixture<WireMockFixture>
{
    private readonly WireMockFixture _fixture;
    private readonly ParameterSerializationApiClient _client;

    public ParameterSerializationApiIntegrationTests(WireMockFixture fixture)
    {
        _fixture = fixture;
        _fixture.Reset();
        _client = new ParameterSerializationApiClient(_fixture.CreateClient());
    }

    [Fact]
    public async Task GetFileWithLabelStyle_ShouldSerializeArrayAsDotPrefixedPathSegment()
    {
        _fixture
            .Server.Given(Request.Create().WithPath("/files/.report,archive.tar.gz").UsingGet())
            .RespondWith(Response.Create().WithStatusCode(HttpStatusCode.NoContent));

        await _client.getFileWithLabelStyle(
            ["report", "archive.tar.gz"],
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    public async Task GetWithMatrixParams_ShouldSerializeObjectPropertiesAsMatrixParameters()
    {
        _fixture
            .Server.Given(Request.Create().WithPath("/matrix-resource/*").UsingGet())
            .RespondWith(Response.Create().WithStatusCode(HttpStatusCode.NoContent));

        await _client.getWithMatrixParams(
            new ParameterSerializationApiClient_params("blue", "large"),
            TestContext.Current.CancellationToken
        );

        _fixture
            .Server.LogEntries.Single()
            .RequestMessage?.Url.ShouldContain("/matrix-resource/;color=blue;size=large");
    }

    [Fact]
    public async Task SearchDeepObject_ShouldSerializeNestedPropertiesWithBracketedKeys()
    {
        _fixture
            .Server.Given(Request.Create().WithPath("/filter-search").UsingGet())
            .RespondWith(Response.Create().WithStatusCode(HttpStatusCode.NoContent));

        await _client.searchDeepObject(
            new ParameterSerializationApiClient_filter(
                "Admin",
                true,
                new ParameterSerializationApiClient_filter_range(1, 10)
            ),
            TestContext.Current.CancellationToken
        );

        _fixture
            .Server.LogEntries.Single()
            .RequestMessage?.Url.ShouldContain(
                "?filter%5Brole%5D=Admin&filter%5Bactive%5D=true&filter%5Brange%5D%5Bstart%5D=1&filter%5Brange%5D%5Bend%5D=10"
            );
    }

    [Fact]
    public async Task SearchFormObject_ShouldSerializeNonExplodedPropertiesAsCommaSeparatedValues()
    {
        _fixture
            .Server.Given(Request.Create().WithPath("/form-search").UsingGet())
            .RespondWith(Response.Create().WithStatusCode(HttpStatusCode.NoContent));

        await _client.searchFormFilter(
            new ParameterSerializationApiClient_criteria("Admin", true),
            TestContext.Current.CancellationToken
        );

        _fixture
            .Server.LogEntries.Single()
            .RequestMessage?.Url.ShouldEndWith("?criteria=role%2CAdmin%2Cactive%2Ctrue");
    }

    [Fact]
    public async Task FetchProxyUrl_ShouldPreserveReservedQueryCharacters()
    {
        const string targetUrl = "https://example.com/resource";
        _fixture
            .Server.Given(
                Request
                    .Create()
                    .WithPath("/proxy/fetch")
                    .WithParam("targetUrl", targetUrl)
                    .UsingGet()
            )
            .RespondWith(Response.Create().WithStatusCode(HttpStatusCode.NoContent));

        await _client.fetchProxyUrl(new Uri(targetUrl), TestContext.Current.CancellationToken);

        _fixture
            .Server.LogEntries.Single()
            .RequestMessage?.Url.ShouldContain($"targetUrl={targetUrl}");
    }
}
