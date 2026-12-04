namespace Rubblework.OpenAPI.Test;

public sealed class ClientGenerationOpenApiGeneratorTests
{
    // TODO: implement when we support multiple content types
    //     [Fact]
    //     public void BinaryDownloadStream()
    //     {
    //         const string path = "TestData/Valid/ClientGeneration/binary-download-stream.json";
    //         var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //         TestHelper.VerifySnapshot(path, source);
    //     }
    [Fact]
    public void DeprecatedAnnotations()
    {
        const string path = "TestData/Valid/ClientGeneration/deprecated-annotations.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    // TODO: implement when we support multiple content types
    // [Fact]
    // public void FormUrlEncodedRequests()
    // {
    //     const string path = "TestData/Valid/ClientGeneration/form-url-encoded-requests.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    [Fact]
    public void HierarchicalTagGrouping()
    {
        const string path = "TestData/Valid/ClientGeneration/hierarchical-tag-grouping.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void IntegerEnumParameter()
    {
        const string path = "TestData/Valid/Parameters/integer-enum-parameter.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    // TODO: implement when we support multiple content types
    // [Fact]
    // public void MultiSchemaContentNegotiation()
    // {
    //     const string path = "TestData/Valid/ClientGeneration/multi-schema-content-negotiation.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    [Fact]
    public void MultiStatusDistinctModels()
    {
        const string path = "TestData/Valid/ClientGeneration/multi-status-distinct-models.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void Multiple2XxReturnTypes()
    {
        const string path = "TestData/Valid/ClientGeneration/multiple-2xx-return-types.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void NotModified304()
    {
        const string path = "TestData/Valid/ClientGeneration/not-modified-304.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    // TODO: handle this case for security schemes
    [Fact]
    public void OperationSecurityOverrides()
    {
        const string path = "TestData/Valid/ClientGeneration/operation-security-overrides.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void OptionalParametersWithDefaults()
    {
        const string path =
            "TestData/Valid/ClientGeneration/optional-parameters-with-defaults.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    // TODO: handle this types
    // [Fact]
    // public void PaginationWrappers()
    // {
    //     const string path = "TestData/Valid/ClientGeneration/pagination-wrappers.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    // TODO: handle this types for list in query parameters with explode and not explode
    // [Fact]
    // public void ParameterCollectionFormats()
    // {
    //     const string path = "TestData/Valid/ClientGeneration/parameter-collection-formats.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    [Fact]
    public void PartialContentRange206()
    {
        const string path = "TestData/Valid/ClientGeneration/partial-content-range-206.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void PathParameterTypes()
    {
        const string path = "TestData/Valid/ClientGeneration/path-parameter-types.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void RateLimiting429()
    {
        const string path = "TestData/Valid/ClientGeneration/rate-limiting-429.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    // TODO: handle read and write only properties
    [Fact]
    public void ReadWriteOnlyProperties()
    {
        const string path = "TestData/Valid/ClientGeneration/read-write-only-properties.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void RedirectResponses()
    {
        const string path = "TestData/Valid/ClientGeneration/redirect-responses.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void RootArrayPayloads()
    {
        const string path = "TestData/Valid/ClientGeneration/root-array-payloads.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void RootPrimitivePayloads()
    {
        const string path = "TestData/Valid/ClientGeneration/root-primitive-payloads.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
