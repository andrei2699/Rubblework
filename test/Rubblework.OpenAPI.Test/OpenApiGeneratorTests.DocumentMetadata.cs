namespace Rubblework.OpenAPI.Test;

public sealed class DocumentMetadataOpenApiGeneratorTests
{
    [Fact]
    public void DocumentSelfAndDialect()
    {
        const string path = "TestData/Valid/DocumentMetadata/document-self-and-dialect.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void InfoVariants()
    {
        const string path = "TestData/Valid/DocumentMetadata/info-variants.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void SpecificationExtensions()
    {
        const string path = "TestData/Valid/DocumentMetadata/specification-extensions.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
