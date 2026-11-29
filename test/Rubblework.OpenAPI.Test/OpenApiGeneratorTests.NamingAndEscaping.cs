namespace Rubblework.OpenAPI.Test;

public sealed partial class OpenApiGeneratorTests
{
    [Fact]
    public void CSharpReservedKeywords()
    {
        const string path = "TestData/Valid/NamingAndEscaping/csharp-reserved-keywords.json";
        var source = GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void NumericLeadingIdentifiers()
    {
        const string path = "TestData/Valid/NamingAndEscaping/numeric-leading-identifiers.json";
        var source = GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void SpecialCharactersInNames()
    {
        const string path = "TestData/Valid/NamingAndEscaping/special-characters-in-names.json";
        var source = GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }
}
