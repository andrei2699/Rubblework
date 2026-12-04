using Rubblework.OpenApi.Generation.Context;
using Rubblework.OpenApi.Generation.Format;
using GeneratedArray = Rubblework.OpenApi.Generation.Context.Array;
using GeneratedDictionary = Rubblework.OpenApi.Generation.Context.Dictionary;
using GeneratedRecord = Rubblework.OpenApi.Generation.Context.Record;

namespace Rubblework.OpenAPI.Test;

public sealed class FormattingTests
{
    [Fact]
    public void FormattingStrategyNormalizesGeneratedCodeLayout()
    {
        var formattingStrategy = new RoslynCodeFormattingStrategy();

        var formattedSource = formattingStrategy.Format("class Client{void Get(){}}");

        Assert.Equal("class Client\n{\n    void Get()\n    {\n    }\n}", formattedSource);
    }

    [Fact]
    public void TypeNamePolicyFormatsNullableTypesInsideCollections()
    {
        var pet = new GeneratedRecord("Pet", false, [], [], null);
        var typeLookup = new GeneratedTypeLookup(
            new Dictionary<string, GeneratedType> { ["Pet"] = pet }
        );
        var snippetWriter = new CodeSnippetWriter(
            typeLookup,
            new PrefixedGeneratedTypeNamePolicy("Client_")
        );
        var array = new GeneratedArray(
            new GeneratedTypeReference.Reference { Name = "Pet", IsNullable = true },
            false,
            false
        );

        var formattedType = CodeSnippet.FromTypeReference(array).Compile(snippetWriter);

        Assert.Equal("global::System.Collections.Generic.List<Client_Pet?>", formattedType);
    }

    [Fact]
    public void TypeNamePolicySupportsNoPrefixForDeclarations()
    {
        var pet = new GeneratedRecord("Pet", false, [], [], null);
        var snippetWriter = new CodeSnippetWriter(
            new GeneratedTypeLookup(new Dictionary<string, GeneratedType> { ["Pet"] = pet }),
            new PrefixedGeneratedTypeNamePolicy("")
        );

        var declarationName = CodeSnippet
            .FromString("")
            .WithDeclarationName(pet)
            .Compile(snippetWriter);

        Assert.Equal("Pet", declarationName);
    }

    [Fact]
    public void TypeNamePolicyFormatsNullableTypesInNestedCollections()
    {
        var pet = new GeneratedRecord("Pet", false, [], [], null);
        var dictionary = new GeneratedDictionary(
            new GeneratedTypeReference.Reference { Name = "Pet", IsNullable = true },
            false
        );
        var typeLookup = new GeneratedTypeLookup(
            new Dictionary<string, GeneratedType> { ["Pet"] = pet, ["PetDictionary"] = dictionary }
        );
        var snippetWriter = new CodeSnippetWriter(
            typeLookup,
            new PrefixedGeneratedTypeNamePolicy("Client_")
        );
        var array = new GeneratedArray(
            new GeneratedTypeReference.Reference { Name = "PetDictionary", IsNullable = false },
            false,
            false
        );

        var formattedType = CodeSnippet.FromTypeReference(array).Compile(snippetWriter);

        Assert.Equal(
            "global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, Client_Pet?>>",
            formattedType
        );
    }
}
