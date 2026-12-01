using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Record(string Name, List<Parameter> Parameters)
    : IGeneratedType,
        ICodeFormatter
{
    public string GetTypeName() => Name;

    public CodeSnippet Format()
    {
        var nullableParametersAtTheEnd = Parameters.OrderBy(p => p.DefaultValue is not null);

        var parametersString = CodeSnippet.Join(
            ", ",
            nullableParametersAtTheEnd.Select(p => p.Format())
        );

        return CodeSnippet
            .FromString("public sealed record ")
            .WithIdentifier(this, false)
            .WithString("(")
            .WithSnippet(parametersString)
            .WithString(");");
    }
}
