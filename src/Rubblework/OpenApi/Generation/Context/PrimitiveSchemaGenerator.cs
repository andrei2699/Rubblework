using Microsoft.OpenApi;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed class PrimitiveSchemaGenerator : ISchemaTypeGenerator
{
    public bool CanGenerate(IOpenApiSchema schema)
    {
        return SchemaTypeGeneration.GetNonNullableType(schema) switch
        {
            JsonSchemaType.Boolean
            or JsonSchemaType.Integer
            or JsonSchemaType.Number
            or JsonSchemaType.String
            or JsonSchemaType.Null => true,
            null when schema.Properties is null => true,
            _ => false,
        };
    }

    public GeneratedTypeGenerationResult Generate(
        string generatedTypeName,
        IOpenApiSchema schema,
        SchemaGenerationMode mode
    )
    {
        var isNullable = SchemaTypeGeneration.IsNullable(schema);

        return SchemaTypeGeneration.GetNonNullableType(schema) switch
        {
            JsonSchemaType.Boolean => SchemaTypeGeneration.Resolved(
                new Primitive("bool", isNullable)
            ),
            JsonSchemaType.Integer => SchemaTypeGeneration.Resolved(
                new Primitive(GetIntegerType(schema.Format), isNullable)
            ),
            JsonSchemaType.Number => SchemaTypeGeneration.Resolved(
                new Primitive(GetNumberType(schema.Format), isNullable)
            ),
            JsonSchemaType.String => SchemaTypeGeneration.Resolved(
                new Primitive(GetStringType(schema.Format), isNullable)
            ),
            null or JsonSchemaType.Null => SchemaTypeGeneration.Resolved(
                new Primitive("object", true)
            ),
            _ => throw new ArgumentOutOfRangeException(nameof(schema)),
        };
    }

    private static string GetIntegerType(string? format)
    {
        return format switch
        {
            "uint16" => "global::System.UInt16",
            "uint32" => "global::System.UInt32",
            "uint64" => "global::System.UInt64",
            "int16" => "global::System.Int16",
            "int32" => "global::System.Int32",
            "int64" => "global::System.Int64",
            _ => "int",
        };
    }

    private static string GetNumberType(string? format)
    {
        return format switch
        {
            "float" => "float",
            _ => "double",
        };
    }

    private static string GetStringType(string? format)
    {
        return format switch
        {
            "date" => "global::System.DateOnly",
            "time" => "global::System.TimeOnly",
            "date-time" => "global::System.DateTimeOffset",
            "duration" => "global::System.TimeSpan",
            "uri" or "url" => "global::System.Uri",
            "uuid" or "guid" => "global::System.Guid",
            "byte" => "byte[]",
            "binary" => "global::System.IO.Stream",
            _ => "string",
        };
    }
}
