using Microsoft.OpenApi;

namespace Rubblework.OpenApi.Generation.Context;

internal static class SchemaTypeGeneration
{
    public static bool IsType(IOpenApiSchema schema, JsonSchemaType expectedType)
    {
        var schemaType = GetNonNullableType(schema);
        return schemaType == expectedType;
    }

    public static bool IsNullable(IOpenApiSchema schema)
    {
        return schema.Type is not null
            && (schema.Type & JsonSchemaType.Null) == JsonSchemaType.Null;
    }

    public static JsonSchemaType? GetNonNullableType(IOpenApiSchema schema)
    {
        var schemaType = schema.Type;
        if (schemaType is null)
        {
            return null;
        }

        return IsNullable(schema) ? schemaType & ~JsonSchemaType.Null : schemaType;
    }

    public static GeneratedTypeGenerationResult Resolved(GeneratedType type)
    {
        return new GeneratedTypeGenerationResult(GeneratedTypeReference.FromResolved(type), []);
    }
}
