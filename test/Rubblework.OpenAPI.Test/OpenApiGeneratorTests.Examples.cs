namespace Rubblework.OpenAPI.Test;

public sealed class ExamplesOpenApiGeneratorTests
{
    [Fact]
    public void MultipleExamples()
    {
        const string path = "TestData/Valid/Examples/multiple-examples.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
