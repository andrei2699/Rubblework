using Microsoft.OpenApi;

namespace Rubblework.OpenApi.Generation.Context;

internal interface ISchemaTypeGenerator
{
    bool CanGenerate(IOpenApiSchema schema);

    GeneratedTypeGenerationResult Generate(
        string generatedTypeName,
        IOpenApiSchema schema,
        SchemaGenerationMode mode
    );
}
