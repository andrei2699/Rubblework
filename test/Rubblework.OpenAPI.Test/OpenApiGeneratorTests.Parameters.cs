namespace Rubblework.OpenAPI.Test;

public sealed class ParametersOpenApiGeneratorTests
{
    [Fact]
    public void IntegerEnumParameter()
    {
        const string path = "TestData/Valid/Parameters/integer-enum-parameter.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    // TODO: Disambiguate generated parameter names shared across locations.
    // [Fact]
    // public void SameNameDifferentLocations()
    // {
    //     const string path = "TestData/Valid/Parameters/same-name-different-locations.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    // TODO: Support cookie parameters.
    // [Fact]
    // public void CookieParameters()
    // {
    //     const string path = "TestData/Valid/Parameters/cookie-parameters.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    // TODO: Support OpenAPI 3.2 querystring parameters.
    // [Fact]
    // public void QuerystringParameter()
    // {
    //     const string path = "TestData/Valid/Parameters/querystring-parameter.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }

    // TODO: Support query/header parameter fixtures without dropping cookie parameters.
    // [Fact]
    // public void QueryAndHeaderParameters()
    // {
    //     const string path = "TestData/Valid/Parameters/query-and-header-parameters.json";
    //     var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);
    //
    //     TestHelper.VerifySnapshot(path, source);
    // }
}
