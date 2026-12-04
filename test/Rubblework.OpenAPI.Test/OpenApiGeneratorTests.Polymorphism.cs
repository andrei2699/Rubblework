namespace Rubblework.OpenAPI.Test;

public sealed class PolymorphismOpenApiGeneratorTests
{
    [Fact]
    public void DiscriminatorExplicitMapping()
    {
        const string path = "TestData/Valid/Polymorphism/discriminator-explicit-mapping.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void DiscriminatorImplicitMapping()
    {
        const string path = "TestData/Valid/Polymorphism/discriminator-implicit-mapping.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void DiscriminatorSpecialPropertyName()
    {
        const string path = "TestData/Valid/Polymorphism/discriminator-special-property-name.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    // TODO: handle enums
    [Fact]
    public void DiscriminatorWithEnums()
    {
        const string path = "TestData/Valid/Polymorphism/discriminator-with-enums.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void MixedTypeUnions()
    {
        const string path = "TestData/Valid/Polymorphism/mixed-type-unions.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void MultiLevelInheritance()
    {
        const string path = "TestData/Valid/Polymorphism/multi-level-inheritance.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void NestedPolymorphicModels()
    {
        const string path = "TestData/Valid/Polymorphism/nested-polymorphic-models.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void PolymorphicArray()
    {
        const string path = "TestData/Valid/Polymorphism/polymorphic-array.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void PolymorphicAstTree()
    {
        const string path = "TestData/Valid/Polymorphism/polymorphic-ast-tree.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void PolymorphicDictionary()
    {
        const string path = "TestData/Valid/Polymorphism/polymorphic-dictionary.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void PrimitiveUnions()
    {
        const string path = "TestData/Valid/Polymorphism/primitive-unions.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void ResponsePolymorphic()
    {
        const string path = "TestData/Valid/Polymorphism/response-polymorphic.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void UntaggedUnionNoDiscriminator()
    {
        const string path = "TestData/Valid/Polymorphism/untagged-union-no-discriminator.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
