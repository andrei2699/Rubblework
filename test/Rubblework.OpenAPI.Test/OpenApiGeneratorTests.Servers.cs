namespace Rubblework.OpenAPI.Test;

public sealed partial class OpenApiGeneratorTests
{
    [Fact]
    public void OperationServerOverride()
    {
        const string path = "TestData/Valid/Servers/operation-server-override.json";
        var source = GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void RelativeServerUrls()
    {
        const string path = "TestData/Valid/Servers/relative-server-urls.json";
        var source = GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void TemplatedServerVariables()
    {
        const string path = "TestData/Valid/Servers/templated-server-variables.json";
        var source = GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
