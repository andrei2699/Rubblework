using Rubblework.OpenAPI.V3._2;

namespace Rubblework.OpenAPI.Test;

public sealed class ParserTests
{
    private readonly JsonParser _jsonParser = new();

    [Fact]
    public async Task ShouldParseMinimumWithComponents()
    {
        await using var stream = TestDataReader.ReadStream(
            "TestData/Valid/minimum-with-components.json"
        );

        var openApiDescription = await _jsonParser.ParseAsync(
            stream,
            TestContext.Current.CancellationToken
        );

        Assert.Equal(
            EmptyOpenApiDescription() with
            {
                Components = new OpenApiComponents(),
            },
            openApiDescription
        );
    }

    [Fact]
    public async Task ShouldParseMinimumWithPaths()
    {
        await using var stream = TestDataReader.ReadStream(
            "TestData/Valid/minimum-with-paths.json"
        );

        var openApiDescription = await _jsonParser.ParseAsync(
            stream,
            TestContext.Current.CancellationToken
        );

        Assert.Equal(
            EmptyOpenApiDescription() with
            {
                Paths = new OpenApiPaths(),
            },
            openApiDescription
        );
    }

    [Fact]
    public async Task ShouldParseMinimumWithWebhooks()
    {
        await using var stream = TestDataReader.ReadStream(
            "TestData/Valid/minimum-with-webhooks.json"
        );

        var openApiDescription = await _jsonParser.ParseAsync(
            stream,
            TestContext.Current.CancellationToken
        );

        Assert.Equivalent(
            EmptyOpenApiDescription() with
            {
                Webhooks = new Dictionary<string, OpenApiPathItem>(),
            },
            openApiDescription
        );
    }

    private static OpenApiDescription EmptyOpenApiDescription()
    {
        return new OpenApiDescription(
            OpenApi: "3.2",
            Info: MinimumOpenApiInfo(),
            Self: null,
            JsonSchemaDialect: null,
            Servers: null,
            Webhooks: null,
            Paths: null,
            Components: null,
            SecurityRequirement: null,
            Tags: null,
            ExternalDocs: null
        );
    }

    private static OpenApiInfo MinimumOpenApiInfo()
    {
        return new OpenApiInfo(
            Title: "Spec",
            Version: "1.0.0",
            Summary: null,
            Description: null,
            TermsOfService: null,
            Contact: null,
            License: null
        );
    }
}
