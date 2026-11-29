using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Union(string Name, List<GeneratedType> Types)
    : IGeneratedType,
        ICodeFormatter
{
    public string GetTypeName() => Name;

    public CodeSnippet Format()
    {
        var typesString = CodeSnippet.Join(
            ", ",
            Types.Select(p => CodeSnippet.FromGeneratedType(p, false))
        );

        return CodeSnippet
            .FromString("public union ")
            .WithIdentifier(this, false)
            .WithString("(")
            .WithSnippet(typesString)
            .WithString(");");
    }
}
