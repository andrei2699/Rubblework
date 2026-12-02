using System.Text.Json.Nodes;
using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Parameter(
    string Name,
    GeneratedType Type,
    JsonNode? DefaultValue,
    string? DeprecatedMessage
) : RecordField(Name, DeprecatedMessage)
{
    public override CodeSnippet Format(GeneratedType? ownerType)
    {
        return GetDeprecatedAttributeSnippetIfNeeded(ownerType)
            .WithIdentifier(Type)
            .WithString($" {GetNormalizedName()}{GetFormattedDefaultValue()}");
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
