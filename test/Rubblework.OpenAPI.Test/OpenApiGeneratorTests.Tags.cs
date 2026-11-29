namespace Rubblework.OpenAPI.Test;

public sealed partial class OpenApiGeneratorTests
{
    [Fact]
    public void HierarchicalTags()
    {
        const string path = "TestData/Valid/Tags/hierarchical-tags.json";
        var source = GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
