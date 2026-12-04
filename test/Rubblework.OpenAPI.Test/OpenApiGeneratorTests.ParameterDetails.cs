namespace Rubblework.OpenAPI.Test;

public sealed class ParameterDetailsOpenApiGeneratorTests
{
    [Fact]
    public void ConditionalRequestHeaders()
    {
        const string path = "TestData/Valid/ParameterDetails/conditional-request-headers.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    // TODO: Support label-style path parameters.
    // [Fact]
    // public void LabelPathParameters()
    // {
    //     const string path = "TestData/Valid/ParameterDetails/label-path-parameters.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    // TODO: Support matrix-style path parameters.
    // [Fact]
    // public void MatrixPathParameters()
    // {
    //     const string path = "TestData/Valid/ParameterDetails/matrix-path-parameters.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    // TODO: Honor allowEmptyValue during query serialization.
    // [Fact]
    // public void QueryAllowEmptyValue()
    // {
    //     const string path = "TestData/Valid/ParameterDetails/query-allow-empty-value.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    // TODO: Honor allowReserved during query serialization.
    // [Fact]
    // public void QueryAllowReserved()
    // {
    //     const string path = "TestData/Valid/ParameterDetails/query-allow-reserved.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }
}
