namespace Rubblework.OpenAPI.Test;

public sealed class DynamicAndUntypedOpenApiGeneratorTests
{
    [Fact]
    public void DynamicDictionaries()
    {
        const string path = "TestData/Valid/DynamicAndUntyped/dynamic-dictionaries.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void UntypedObjectsAndLists()
    {
        const string path = "TestData/Valid/DynamicAndUntyped/untyped-objects-and-lists.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
