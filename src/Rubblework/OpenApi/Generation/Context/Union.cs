using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Union(string Name, List<GeneratedType> Types) : ICodeFormatter
{
    public CodeSnippet Format()
    {
        var typesString = CodeSnippet.Join(
            ", ",
            Types.Select(p => CodeSnippet.FromIdentifier(p.GetTypeName()))
        );

        return CodeSnippet
            .FromString("public union ")
            .WithIdentifier(Name)
            .WithString("(")
            .WithSnippet(typesString)
            .WithString(");");
    }
}
