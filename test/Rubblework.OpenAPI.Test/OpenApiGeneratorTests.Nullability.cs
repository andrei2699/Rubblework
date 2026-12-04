namespace Rubblework.OpenAPI.Test;

public sealed class NullabilityOpenApiGeneratorTests
{
    // TODO: Support null variants in oneOf schemas.
    // [Fact]
    // public void NullableArrayOfNullableObjects()
    // {
    //     const string path = "TestData/Valid/Nullability/nullable-array-of-nullable-objects.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }
    //
    // [Fact]
    // public void NullableDictionaryValues()
    // {
    //     const string path = "TestData/Valid/Nullability/nullable-dictionary-values.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    [Fact]
    public void NullableEnum()
    {
        const string path = "TestData/Valid/Nullability/nullable-enum.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    // TODO: Support null variants in oneOf schemas.
    // [Fact]
    // public void NullableOneOfPatterns()
    // {
    //     const string path = "TestData/Valid/Nullability/nullable-one-of-patterns.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }
    //
    // [Fact]
    // public void NullablePolymorphicReference()
    // {
    //     const string path = "TestData/Valid/Nullability/nullable-polymorphic-reference.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    [Fact]
    public void NullablePolymorphicSubtypes()
    {
        const string path = "TestData/Valid/Nullability/nullable-polymorphic-subtypes.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void NullableQueryAndHeaderParameters()
    {
        const string path = "TestData/Valid/Nullability/nullable-query-and-header-parameters.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    // TODO: Support null variants in oneOf schemas.
    // [Fact]
    // public void NullableRequestBody()
    // {
    //     const string path = "TestData/Valid/Nullability/nullable-request-body.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }
    //
    // [Fact]
    // public void NullableResponses()
    // {
    //     const string path = "TestData/Valid/Nullability/nullable-responses.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    // TODO: Support tuple schemas before adding a nullable tuple snapshot.
    // [Fact]
    // public void NullableTuple()
    // {
    //     const string path = "TestData/Valid/Nullability/nullable-tuple.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }
}
