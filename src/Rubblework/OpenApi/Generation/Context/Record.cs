using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Record(
    string Name,
    bool IsNullable,
    List<Parameter> Parameters,
    List<Constant> Constants
) : GeneratedType(IsNullable), ICodeFormatter
{
    public override string GetTypeName() => Name;

    public CodeSnippet Format()
    {
        var nullableParametersAtTheEnd = Parameters.OrderBy(p => p.DefaultValue is not null);

        var parametersString = CodeSnippet.Join(
            ", ",
            nullableParametersAtTheEnd.Select(p => p.Format())
        );

        var recordDefinitionSnippet = CodeSnippet
            .FromString("public sealed record ")
            .WithTypeName(this)
            .WithString("(")
            .WithSnippet(parametersString)
            .WithString(")");

        if (Constants.Count <= 0)
        {
            return recordDefinitionSnippet.WithString(";");
        }

        var constantsString = CodeSnippet.Join("\n", Constants.Select(c => c.Format()));

        return recordDefinitionSnippet
            .WithNewLine()
            .WithStringNewLine("{")
            .WithSnippet(constantsString)
            .WithNewLine()
            .WithStringNewLine("}");
    }
}
