namespace Rubblework.OpenAPI.Test;

public sealed class LinksOpenApiGeneratorTests
{
    [Fact]
    public void LinkWithServerAndExpressions()
    {
        const string path = "TestData/Valid/Links/link-with-server-and-expressions.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
