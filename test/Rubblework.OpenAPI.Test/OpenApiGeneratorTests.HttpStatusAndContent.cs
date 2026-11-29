namespace Rubblework.OpenAPI.Test;

public sealed partial class OpenApiGeneratorTests
{
    // TODO: add the rest of the HttpStatusAndContent cases
    [Fact]
    public void WildcardStatusCodes()
    {
        const string path = "TestData/Valid/HttpStatusAndContent/wildcard-status-codes.json";
        var source = GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
