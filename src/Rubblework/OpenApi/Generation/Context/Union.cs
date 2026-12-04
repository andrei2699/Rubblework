using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Union(
    string Name,
    bool IsNullable,
    List<GeneratedTypeReference> TypeReferences
) : GeneratedType(IsNullable), ICodeFormatter
{
    public override string GetTypeName() => Name;

    public CodeSnippet Format(Dictionary<string, GeneratedType> context, GeneratedType? ownerType)
    {
        var types = GetTypes(context);
        var typesString = CodeSnippet.Join(", ", types.Select(CodeSnippet.FromIdentifier));

        return CodeSnippet
            .FromString("public union ")
            .WithTypeName(this)
            .WithString("(")
            .WithSnippet(typesString)
            .WithString(");");
    }

    private List<GeneratedType> GetTypes(Dictionary<string, GeneratedType> context)
    {
        return [.. TypeReferences.Select(r => context[r.Name])];
    }
}
