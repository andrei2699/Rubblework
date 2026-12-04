using System.Text.Json.Nodes;
using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal enum ParameterSerializationStyle
{
    Form,
    SpaceDelimited,
    PipeDelimited,
    DeepObject,
    Simple,
    Label,
    Matrix,
}

internal sealed record Parameter(
    string Name,
    GeneratedTypeReference TypeReference,
    bool IsNullable,
    JsonNode? DefaultValue,
    string? DeprecatedMessage,
    ParameterSerializationStyle Style,
    bool Explode,
    bool AllowReserved
) : RecordField(Name, DeprecatedMessage)
{
    public override CodeSnippet Format(
        IGeneratedTypeLookup context,
        string? obsoleteAttributeTarget
    )
    {
        var type = context[TypeReference.Name];

        type = type with { IsNullable = type.IsNullable | IsNullable };

        var formattedDefaultValue = GetFormattedDefaultValue(type);

        return GetDeprecatedAttributeSnippetIfNeeded(obsoleteAttributeTarget)
            .WithTypeReference(type)
            .WithString(" ")
            .WithIdentifier(GetNormalizedName())
            .WithSnippet(formattedDefaultValue);
    }

    private CodeSnippet GetFormattedDefaultValue(GeneratedType type)
    {
        if (DefaultValue is null)
        {
            return CodeSnippet.FromString("");
        }

        if (type is EnumType enumType)
        {
            return CodeSnippet
                .FromString(" = ")
                .WithDeclarationName(enumType)
                .WithString($".{enumType.GetMemberIdentifier(DefaultValue)}");
        }

        return CodeSnippet.FromString(
            DefaultValue switch
            {
                JsonValue value when value.TryGetValue(out string? str) => $" = \"{str}\"",
                JsonArray => " = default!",
                _ => $" = {DefaultValue}",
            }
        );
    }
}
