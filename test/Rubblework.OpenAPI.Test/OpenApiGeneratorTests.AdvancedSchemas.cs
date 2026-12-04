namespace Rubblework.OpenAPI.Test;

public sealed class AdvancedSchemasOpenApiGeneratorTests
{
    // TODO: Support allOf property narrowing and refinement.
    // [Fact]
    // public void AllOfPropertyNarrowing()
    // {
    //     const string path = "TestData/Valid/AdvancedSchemas/all-of-property-narrowing.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    // TODO: Support boolean schemas before adding a snapshot test.
    // [Fact]
    // public void BooleanLiteralSchemas()
    // {
    //     const string path = "TestData/Valid/AdvancedSchemas/boolean-literal-schemas.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    // TODO: Support JSON Schema dynamic anchors and references.
    // [Fact]
    // public void DynamicAnchorsAndRefs()
    // {
    //     const string path = "TestData/Valid/AdvancedSchemas/dynamic-anchors-and-refs.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    // TODO: Support propertyNames and contains schema validation.
    // [Fact]
    // public void PropertyNamesAndContains()
    // {
    //     const string path = "TestData/Valid/AdvancedSchemas/property-names-and-contains.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    // TODO: Resolve references to schemas declared in $defs.
    // [Fact]
    // public void SchemaLocalDefs()
    // {
    //     const string path = "TestData/Valid/AdvancedSchemas/schema-local-defs.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    // TODO: Support unevaluatedProperties and unevaluatedItems validation.
    // [Fact]
    // public void UnevaluatedPropertiesAndItems()
    // {
    //     const string path = "TestData/Valid/AdvancedSchemas/unevaluated-properties-and-items.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    [Fact]
    public void MutualRecursiveSchemas()
    {
        const string path = "TestData/Valid/AdvancedSchemas/mutual-recursive-schemas.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
