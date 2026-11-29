namespace Rubblework.OpenAPI.Test;

public sealed partial class OpenApiGeneratorTests
{
    [Fact]
    public void DocumentSelfAndDialect()
    {
        const string path = "TestData/Valid/DocumentMetadata/document-self-and-dialect.json";
        var source = GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void InfoVariants()
    {
        const string path = "TestData/Valid/DocumentMetadata/info-variants.json";
        var source = GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void SpecificationExtensions()
    {
        const string path = "TestData/Valid/DocumentMetadata/specification-extensions.json";
        var source = GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
