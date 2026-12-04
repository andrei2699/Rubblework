namespace Rubblework.OpenAPI.Test;

public sealed class HttpStatusAndContentOpenApiGeneratorTests
{
    // TODO: add the rest of the HttpStatusAndContent cases
    [Fact]
    public void WildcardStatusCodes()
    {
        const string path = "TestData/Valid/HttpStatusAndContent/wildcard-status-codes.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
