namespace Rubblework.OpenAPI.Test;

public sealed class ReferencesOpenApiGeneratorTests
{
    [Fact]
    public void InternalComponentRefs()
    {
        const string path = "TestData/Valid/References/internal-component-refs.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void RefWithOverrides()
    {
        const string path = "TestData/Valid/References/ref-with-overrides.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    // TODO: handle the external references case
    // [Fact]
    // public void ReferencesInternalAndExternal()
    // {
    //     const string path = "TestData/Valid/References/references-internal-and-external.json";
    //     var source = GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }
}
