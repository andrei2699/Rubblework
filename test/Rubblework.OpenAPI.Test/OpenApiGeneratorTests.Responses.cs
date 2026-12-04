namespace Rubblework.OpenAPI.Test;

public sealed class ResponsesOpenApiGeneratorTests
{
    [Fact]
    public void MultipleStatusCodes()
    {
        const string path = "TestData/Valid/Responses/multiple-status-codes.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    // TODO: Support text/plain response content.
    // [Fact]
    // public void PrimitiveResponses()
    // {
    //     const string path = "TestData/Valid/Responses/primitive-responses.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    [Fact]
    public void ResponseHeaders()
    {
        const string path = "TestData/Valid/Responses/response-headers.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void ResponseLinks()
    {
        const string path = "TestData/Valid/Responses/response-links.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
