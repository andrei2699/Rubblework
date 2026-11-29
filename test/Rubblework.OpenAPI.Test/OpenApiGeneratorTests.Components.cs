namespace Rubblework.OpenAPI.Test;

public sealed partial class OpenApiGeneratorTests
{
    // TODO: add for components-parameters.json

    [Fact]
    public void ComponentsResponses()
    {
        const string path = "TestData/Valid/Components/components-responses.json";
        var source = GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void ComponentsSchemas()
    {
        const string path = "TestData/Valid/Components/components-schemas.json";
        var source = GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
