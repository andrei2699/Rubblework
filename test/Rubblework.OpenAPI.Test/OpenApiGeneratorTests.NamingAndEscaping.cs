namespace Rubblework.OpenAPI.Test;

public sealed class NamingAndEscapingOpenApiGeneratorTests
{
    [Fact]
    public void CSharpReservedKeywords()
    {
        const string path = "TestData/Valid/NamingAndEscaping/csharp-reserved-keywords.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void NumericLeadingIdentifiers()
    {
        const string path = "TestData/Valid/NamingAndEscaping/numeric-leading-identifiers.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void SpecialCharactersInNames()
    {
        const string path = "TestData/Valid/NamingAndEscaping/special-characters-in-names.json";
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
