namespace Rubblework.OpenAPI.Test;

public sealed class TagsOpenApiGeneratorTests
{
    [Fact]
    public void HierarchicalTags()
    {
        const string path = "TestData/Valid/Tags/hierarchical-tags.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
