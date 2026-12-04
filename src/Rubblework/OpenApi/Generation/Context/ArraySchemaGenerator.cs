using Microsoft.OpenApi;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed class ArraySchemaGenerator(SchemaGenerator schemaGenerator) : ISchemaTypeGenerator
{
    public bool CanGenerate(IOpenApiSchema schema)
    {
        return SchemaTypeGeneration.IsType(schema, JsonSchemaType.Array);
    }

    public GeneratedTypeGenerationResult Generate(
        string generatedTypeName,
        IOpenApiSchema schema,
        SchemaGenerationMode mode
    )
    {
        var isNullable = SchemaTypeGeneration.IsNullable(schema);
        if (schema.Items is null)
        {
            var itemType = GeneratedTypeReference.FromResolved(new Primitive("object", true));
            return new GeneratedTypeGenerationResult(
                GeneratedTypeReference.FromResolved(
                    new Array(itemType, isNullable, schema.UniqueItems ?? false)
                ),
                [itemType]
            );
        }

        var generatedItemTypes = schemaGenerator.Generate(
            generatedTypeName,
            schema.Items,
            SchemaGenerationMode.IncludeDiscriminator
        );

        return new GeneratedTypeGenerationResult(
            GeneratedTypeReference.FromResolved(
                new Array(generatedItemTypes.TypeReference, isNullable, schema.UniqueItems ?? false)
            ),
            generatedItemTypes.AllReferences
        );
    }
}
