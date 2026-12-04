using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Record(
    string Name,
    bool IsNullable,
    List<Parameter> Parameters,
    List<Constant> Constants,
    PolymorphicInfo? PolymorphicInfo
) : GeneratedType(IsNullable), ICodeDeclarationFormatter, INamedGeneratedType
{
    public Record? BaseRecord { get; set; }

    public override string GetTypeName() => Name;

    public CodeSnippet Format(Dictionary<string, GeneratedType> context, GeneratedType? ownerType)
    {
        var nullableParametersAtTheEnd = GetNonPolymorphicParameters()
            .OrderBy(p => p.DefaultValue is not null);

        var parametersString = CodeSnippet.Join(
            ", ",
            nullableParametersAtTheEnd.Select(p => p.Format(context, this))
        );

        var recordDefinitionSnippet = CodeSnippet
            .FromString("")
            .WithSnippet(GetPolymorphicAnnotations(context))
            .WithString($"{GetModifiers()} record ")
            .WithDeclarationName(this)
            .WithString("(")
            .WithSnippet(parametersString)
            .WithString(")")
            .WithSnippet(GetBaseRecordDefinition());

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
        return PolymorphicInfo?.DiscriminatorMapping.Count > 0 ? "public closed" : "public sealed";
    }

    private CodeSnippet GetBaseRecordDefinition()
    {
        if (BaseRecord is null)
        {
            return CodeSnippet.FromString("");
        }

        var parametersString = string.Join(
            ", ",
            BaseRecord.GetNonPolymorphicParameters().Select(p => p.Name)
        );

        return CodeSnippet
            .FromString(" : ")
            .WithTypeReference(BaseRecord)
            .WithString($"({parametersString})");
    }

    private CodeSnippet GetPolymorphicAnnotations(Dictionary<string, GeneratedType> context)
    {
        if (PolymorphicInfo is null)
        {
            return CodeSnippet.FromString("");
        }

        var derivedTypesSnippet = CodeSnippet.FromString("");

        foreach (var mapping in PolymorphicInfo.DiscriminatorMapping)
        {
            var typeName = context[mapping.Value.Name];
            derivedTypesSnippet = derivedTypesSnippet
                .WithString(
                    "[global::System.Text.Json.Serialization.JsonDerivedTypeAttribute(typeof("
                )
                .WithTypeReference(typeName)
                .WithStringNewLine($"), typeDiscriminator: \"{mapping.Key}\")]");
        }

        return CodeSnippet
            .FromStringNewLine(
                $"[global::System.Text.Json.Serialization.JsonPolymorphicAttribute(TypeDiscriminatorPropertyName = \"{PolymorphicInfo.DiscriminatorPropertyName}\")]"
            )
            .WithSnippet(derivedTypesSnippet);
    }

    private List<Parameter> GetNonPolymorphicParameters()
    {
        var discriminatorPropertyNames = new HashSet<string>();

        for (var record = this; record is not null; record = record.BaseRecord)
        {
            if (record.PolymorphicInfo is not null)
            {
                discriminatorPropertyNames.Add(record.PolymorphicInfo.DiscriminatorPropertyName);
            }
        }

        return [.. Parameters.Where(p => !discriminatorPropertyNames.Contains(p.Name))];
    }
}
