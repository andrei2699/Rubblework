namespace Rubblework.OpenAPI.Test;

public sealed class SchemasOpenApiGeneratorTests
{
    [Fact]
    public void AllOfMultiInheritance()
    {
        const string path = "TestData/Valid/Schemas/all-of-multi-inheritance.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void ArraysUniqueItemsSet()
    {
        const string path = "TestData/Valid/Schemas/array-unique-items-set.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void Arrays()
    {
        const string path = "TestData/Valid/Schemas/arrays.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void BooleanType()
    {
        const string path = "TestData/Valid/Schemas/boolean-type.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void CompositionAllOf()
    {
        const string path = "TestData/Valid/Schemas/composition-all-of.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void CompositionAnyOf()
    {
        const string path = "TestData/Valid/Schemas/composition-any-of.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void CompositionOneOf()
    {
        const string path = "TestData/Valid/Schemas/composition-one-of.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    // TODO: should add validation support
    // [Fact]
    // public void ConditionalIfThenElse()
    // {
    //     const string path = "TestData/Valid/Schemas/conditional-if-then-else.json";
    //     var source = GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    // TODO: should we have a method/Property that decodes base64 value ?
    [Fact]
    public void ContentEncodingMediaType()
    {
        const string path = "TestData/Valid/Schemas/content-encoding-media-type.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void ContentMediaTypeJwt()
    {
        const string path = "TestData/Valid/Schemas/content-media-type-jwt.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    // TODO: add support for dependent required for validation
    [Fact]
    public void DependentSchemas()
    {
        const string path = "TestData/Valid/Schemas/dependent-schemas.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void Enums()
    {
        const string path = "TestData/Valid/Schemas/enums.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void ExtendedStringFormats()
    {
        const string path = "TestData/Valid/Schemas/extended-string-formats.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void NullableTypes()
    {
        const string path = "TestData/Valid/Schemas/nullable-types.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    // TODO: should we add some "valid" methods to enforce the min,max, etc ?
    [Fact]
    public void NumericMultiplesAndBounds()
    {
        const string path = "TestData/Valid/Schemas/numeric-multiples-and-bounds.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void NumericTypes()
    {
        const string path = "TestData/Valid/Schemas/numeric-types.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void ObjectsAdditionalProperties()
    {
        const string path = "TestData/Valid/Schemas/objects-additional-properties.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void ObjectsBasic()
    {
        const string path = "TestData/Valid/Schemas/objects-basic.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    // TODO: handle validation for patternProperties
    [Fact]
    public void PatternProperties()
    {
        const string path = "TestData/Valid/Schemas/pattern-properties.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    // TODO: handle polymorphism discriminator
    // [Fact]
    // public void PolymorphismDiscriminator()
    // {
    //     const string path = "TestData/Valid/Schemas/polymorphism-discriminator.json";
    //     var source = GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    [Fact]
    public void PrimitiveString()
    {
        const string path = "TestData/Valid/Schemas/primitive-string.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    // TODO: handle recursive references
    // [Fact]
    // public void RecursiveTree()
    // {
    //     const string path = "TestData/Valid/Schemas/recursive-tree.json";
    //     var source = GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    [Fact]
    public void SchemaConst()
    {
        const string path = "TestData/Valid/Schemas/schema-const.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void SchemaDefaultValuesPrimitives()
    {
        const string path = "TestData/Valid/Schemas/schema-default-values-primitives.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    // TODO: handle not validation
    [Fact]
    public void SchemaWithNot()
    {
        const string path = "TestData/Valid/Schemas/schema-with-not.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    // TODO: add tuple validation
    [Fact]
    public void Tuples()
    {
        const string path = "TestData/Valid/Schemas/tuples.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
