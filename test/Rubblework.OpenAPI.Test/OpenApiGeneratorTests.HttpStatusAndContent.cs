namespace Rubblework.OpenAPI.Test;

public sealed class HttpStatusAndContentOpenApiGeneratorTests
{
    // TODO: Support multiple response content types.
    // [Fact]
    // public void ContentNegotiation()
    // {
    //     const string path = "TestData/Valid/HttpStatusAndContent/content-negotiation.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    [Fact]
    public void Informational1Xx()
    {
        const string path = "TestData/Valid/HttpStatusAndContent/informational-1xx.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    // TODO: Support wildcard media types.
    // [Fact]
    // public void WildcardMediaTypes()
    // {
    //     const string path = "TestData/Valid/HttpStatusAndContent/wildcard-media-types.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    [Fact]
    public void WildcardStatusCodes()
    {
        const string path = "TestData/Valid/HttpStatusAndContent/wildcard-status-codes.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
