namespace Rubblework.OpenAPI.Test;

public sealed partial class OpenApiGeneratorTests
{
    [Fact]
    public void MultipleExamples()
    {
        const string path = "TestData/Valid/Examples/multiple-examples.json";
        var source = GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
