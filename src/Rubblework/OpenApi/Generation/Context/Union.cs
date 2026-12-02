using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Union(string Name, bool IsNullable, List<GeneratedType> Types)
    : GeneratedType(IsNullable),
        ICodeFormatter
{
    public override string GetTypeName() => Name;

    public CodeSnippet Format(GeneratedType? ownerType)
    {
        var typesString = CodeSnippet.Join(", ", Types.Select(CodeSnippet.FromIdentifier));

        return CodeSnippet
            .FromString("public union ")
            .WithTypeName(this)
            .WithString("(")
            .WithSnippet(typesString)
            .WithString(");");
    }
}
