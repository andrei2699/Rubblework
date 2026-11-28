namespace Rubblework.OpenAPI.Test;

public sealed partial class OpenApiGeneratorTests
{
    [Fact]
    public void NumericTypes()
    {
        const string path = "TestData/Valid/Schemas/numeric-types.json";
        var source = GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
