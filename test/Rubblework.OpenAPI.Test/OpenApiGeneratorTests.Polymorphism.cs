namespace Rubblework.OpenAPI.Test;

public sealed partial class OpenApiGeneratorTests
{
    // TODO: add the rest of the polymorphism cases
    [Fact]
    public void PrimitiveUnions()
    {
        const string path = "TestData/Valid/Polymorphism/primitive-unions.json";
        var source = GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void UntaggedUnionNoDiscriminator()
    {
        const string path = "TestData/Valid/Polymorphism/untagged-union-no-discriminator.json";
        var source = GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
