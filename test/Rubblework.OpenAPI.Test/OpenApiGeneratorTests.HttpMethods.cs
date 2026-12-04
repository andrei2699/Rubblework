namespace Rubblework.OpenAPI.Test;

public sealed class HttpMethodsOpenApiGeneratorTests
{
    [Fact]
    public void DeleteMethod()
    {
        const string path = "TestData/Valid/HttpMethods/delete-method.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void GetMethod()
    {
        const string path = "TestData/Valid/HttpMethods/get-method.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void HeadOperation()
    {
        const string path = "TestData/Valid/HttpMethods/head-operation.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void NoBodyAction()
    {
        const string path = "TestData/Valid/HttpMethods/no-body-action.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void OptionsOperation()
    {
        const string path = "TestData/Valid/HttpMethods/options-operation.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void PatchMethod()
    {
        const string path = "TestData/Valid/HttpMethods/patch-method.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void PostMethod()
    {
        const string path = "TestData/Valid/HttpMethods/post-method.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void PutMethod()
    {
        const string path = "TestData/Valid/HttpMethods/put-method.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void QueryMethod()
    {
        const string path = "TestData/Valid/HttpMethods/query-method.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    // TODO: Support message/http response content.
    // [Fact]
    // public void TraceOperation()
    // {
    //     const string path = "TestData/Valid/HttpMethods/trace-operation.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }
}
