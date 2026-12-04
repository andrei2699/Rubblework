using System.Text.Json.Nodes;
using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Parameter(
    string Name,
    GeneratedTypeReference TypeReference,
    bool IsNullable,
    JsonNode? DefaultValue,
    string? DeprecatedMessage
) : RecordField(Name, DeprecatedMessage)
{
    public override CodeSnippet Format(
        Dictionary<string, GeneratedType> context,
        GeneratedType? ownerType
    )
    {
        var type = context[TypeReference.Name];

        type = type with { IsNullable = type.IsNullable | IsNullable };

        return GetDeprecatedAttributeSnippetIfNeeded(ownerType)
            .WithTypeReference(type)
            .WithString(" ")
            .WithIdentifier(GetNormalizedName())
            .WithString(GetFormattedDefaultValue());
    }

    private string GetFormattedDefaultValue()
    {
        return DefaultValue switch
        {
            null => "",
            JsonValue value when value.TryGetValue(out string? str) => $" = \"{str}\"",
            JsonArray => " = default!",
            _ => $" = {DefaultValue}",
        };
    }
}
