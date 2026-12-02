using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Record(
    string Name,
    bool IsNullable,
    List<Parameter> Parameters,
    List<Constant> Constants,
    PolymorphicInfo? PolymorphicInfo,
    Record? ParentRecord
) : GeneratedType(IsNullable), ICodeFormatter
{
    public override string GetTypeName() => Name;

    public CodeSnippet Format(Dictionary<string, GeneratedType> context, GeneratedType? ownerType)
    {
        var nullableParametersAtTheEnd = Parameters.OrderBy(p => p.DefaultValue is not null);

        var parametersString = CodeSnippet.Join(
            ", ",
            nullableParametersAtTheEnd.Select(p => p.Format(context, this))
        );

        var recordDefinitionSnippet = CodeSnippet
            .FromString(GetPolymorphicAnnotations())
            .WithString($"{GetModifiers()} record ")
            .WithTypeName(this)
            .WithString("(")
            .WithSnippet(parametersString)
            .WithString(")");

        if (Constants.Count <= 0)
        {
            return recordDefinitionSnippet.WithString(";");
        }

        var constantsString = CodeSnippet.Join(
            "\n",
            Constants.Select(c => c.Format(context, this))
        );

        return recordDefinitionSnippet
            .WithNewLine()
            .WithStringNewLine("{")
            .WithSnippet(constantsString)
            .WithNewLine()
            .WithStringNewLine("}");
    }

    private string GetModifiers()
    {
        return PolymorphicInfo?.Subtypes.Count > 0 ? "public closed" : "public sealed";
    }

    private string GetPolymorphicAnnotations()
    {
        return "";
    }
}
