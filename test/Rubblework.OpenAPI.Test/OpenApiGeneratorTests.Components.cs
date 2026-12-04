namespace Rubblework.OpenAPI.Test;

public sealed class ComponentsOpenApiGeneratorTests
{
    // TODO: Support component parameters before adding a snapshot test.
    // [Fact]
    // public void ComponentsParameters()
    // {
    //     const string path = "TestData/Valid/Components/components-parameters.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    // TODO: Support all component categories before snapshotting the complete components fixture.
    // [Fact]
    // public void ComponentsComplete()
    // {
    //     const string path = "TestData/Valid/Components/components-complete.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    [Fact]
    public void ComponentsResponses()
    {
        const string path = "TestData/Valid/Components/components-responses.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void ComponentsSchemas()
    {
        const string path = "TestData/Valid/Components/components-schemas.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
