using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Union(
    string Name,
    bool IsNullable,
    List<GeneratedTypeReference> TypeReferences
) : GeneratedType(IsNullable), ICodeDeclarationFormatter, INamedGeneratedType
{
    public override string GetTypeName() => Name;

    public CodeSnippet Format(Dictionary<string, GeneratedType> context, GeneratedType? ownerType)
    {
        var types = GetTypes(context);
        var typesString = CodeSnippet.Join(", ", types.Select(CodeSnippet.FromTypeReference));

        return CodeSnippet
            .FromString("public union ")
            .WithDeclarationName(this)
            .WithString("(")
            .WithSnippet(typesString)
            .WithString(");");
    }

    private List<GeneratedType> GetTypes(Dictionary<string, GeneratedType> context)
    {
        return [.. TypeReferences.Select(r => context[r.Name])];
    }
}
