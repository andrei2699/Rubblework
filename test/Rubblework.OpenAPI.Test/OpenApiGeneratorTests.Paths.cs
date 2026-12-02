namespace Rubblework.OpenAPI.Test;

public sealed class PathsOpenApiGeneratorTests
{
    // TODO: handle custom http methods
    // [Fact]
    // public void AdditionalOperations()
    // {
    //     const string path = "TestData/Valid/Paths/additional-operations.json";
    //     var source = GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    [Fact]
    public void CrudOperations()
    {
        const string path = "TestData/Valid/Paths/crud-operations.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void MissingOperationId()
    {
        const string path = "TestData/Valid/Paths/missing-operation-id.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void PathParameters()
    {
        const string path = "TestData/Valid/Paths/path-parameters.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
