using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.OpenApi;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed class EnumSchemaGenerator : ISchemaTypeGenerator
{
    private const string NullSentinelPrefix = "openapi-json-null-sentinel-value-";

    public bool CanGenerate(IOpenApiSchema schema)
    {
        return schema.Enum is { Count: > 0 }
            && SchemaTypeGeneration.GetNonNullableType(schema)
                is JsonSchemaType.String
                    or JsonSchemaType.Integer;
    }

    public GeneratedTypeGenerationResult Generate(
        string generatedTypeName,
        IOpenApiSchema schema,
        SchemaGenerationMode mode
    )
    {
        var kind = GetEnumKind(schema);
        var isNullable = SchemaTypeGeneration.IsNullable(schema);
        var values = GetWireValues(schema, kind, isNullable);
        var isUnsigned = RequiresUnsignedBackingType(generatedTypeName, kind, values);
        var enumValues = CreateEnumValues(values);

        return SchemaTypeGeneration.Resolved(
            new EnumType(generatedTypeName, isNullable, kind, isUnsigned, enumValues)
        );
    }

    private static EnumKind GetEnumKind(IOpenApiSchema schema)
    {
        return SchemaTypeGeneration.GetNonNullableType(schema) switch
        {
            JsonSchemaType.String => EnumKind.String,
            JsonSchemaType.Integer => EnumKind.Integer,
            _ => throw new ArgumentOutOfRangeException(nameof(schema)),
        };
    }

    private static List<string> GetWireValues(IOpenApiSchema schema, EnumKind kind, bool isNullable)
    {
        return
        [
            .. schema
                .Enum!.Where(value => value is not null && !(isNullable && IsNullSentinel(value)))
                .Select(value => EnumType.GetWireValue(value!, kind))
                .Distinct(StringComparer.Ordinal),
        ];
    }

    private static bool RequiresUnsignedBackingType(
        string generatedTypeName,
        EnumKind kind,
        List<string> values
    )
    {
        if (kind != EnumKind.Integer)
        {
            return false;
        }

        var requiresUnsigned = values.Any(IsGreaterThanLongMaxValue);
        var containsNegativeValue = values.Any(value =>
            value.StartsWith("-", StringComparison.Ordinal)
        );

        if (requiresUnsigned && containsNegativeValue)
        {
            throw new InvalidOperationException(
                $"Integer enum '{generatedTypeName}' contains values outside a single supported C# enum range."
            );
        }

        return requiresUnsigned;
    }

    private static bool IsGreaterThanLongMaxValue(string value)
    {
        return ulong.TryParse(
                value,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var parsedValue
            )
            && parsedValue > long.MaxValue;
    }

    private static List<EnumValue> CreateEnumValues(List<string> values)
    {
        var usedIdentifiers = new HashSet<string>(StringComparer.Ordinal);
        var enumValues = new List<EnumValue>();

        foreach (var wireValue in values)
        {
            var name = GenerationUtils.GetNormalizedEnumMemberName(wireValue);
            var identifier = name;
            var suffix = 2;

            while (!usedIdentifiers.Add(identifier.TrimStart('@')))
            {
                identifier = $"{name}_{suffix++}";
            }

            enumValues.Add(new EnumValue(wireValue, identifier));
        }

        return enumValues;
    }

    private static bool IsNullSentinel(JsonNode? value)
    {
        return value is JsonValue jsonValue
            && jsonValue.TryGetValue<string>(out var stringValue)
            && stringValue.StartsWith(NullSentinelPrefix, StringComparison.Ordinal)
            && Guid.TryParseExact(stringValue.Substring(NullSentinelPrefix.Length), "D", out _);
    }
}
