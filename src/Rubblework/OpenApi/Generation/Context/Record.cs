using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Record(string Name, List<Parameter> Parameters)
    : IGeneratedType,
        ICodeFormatter
{
    public string GetTypeName() => Name;

    public CodeSnippet Format()
    {
        var parametersString = CodeSnippet.Join(", ", Parameters.Select(p => p.Format()));

        return CodeSnippet
            .FromString("public sealed record ")
            .WithIdentifier(this, false)
            .WithString("(")
            .WithSnippet(parametersString)
            .WithString(");");
    }
}
