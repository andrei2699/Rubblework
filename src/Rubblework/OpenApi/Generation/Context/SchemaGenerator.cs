using Microsoft.OpenApi;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed class SchemaGenerator
{
    private readonly GeneratedTypeReferenceRegistry _typeReferences;
    private readonly List<ISchemaTypeGenerator> _typeGenerators;

    public SchemaGenerator(GeneratedTypeReferenceRegistry typeReferences)
    {
        _typeReferences = typeReferences;
        _typeGenerators =
        [
            new CompositionSchemaGenerator(this),
            new EnumSchemaGenerator(),
            new ArraySchemaGenerator(this),
            new RecordSchemaGenerator(this),
            new PrimitiveSchemaGenerator(),
        ];
    }

    public GeneratedTypeGenerationResult Generate(
        string generatedTypeName,
        IOpenApiSchema schema,
        SchemaGenerationMode mode
    )
    {
        if (TryGetExistingGeneratedType(schema, out var existingType))
        {
            return new GeneratedTypeGenerationResult(existingType, []);
        }

        var typeGenerator = _typeGenerators.FirstOrDefault(generator =>
            generator.CanGenerate(schema)
        );

        if (typeGenerator is null)
        {
            throw new ArgumentOutOfRangeException(
                nameof(schema),
                $"Unsupported schema type '{schema.Type}' for '{generatedTypeName}'."
            );
        }

        var result = typeGenerator.Generate(generatedTypeName, schema, mode);
        foreach (var reference in result.AllReferences)
        {
            _typeReferences.Register(reference);
        }

        return result;
    }

    private bool TryGetExistingGeneratedType(
        IOpenApiSchema schema,
        out GeneratedTypeReference generatedTypeReference
    )
    {
        if (
            schema is OpenApiSchemaReference { Reference.Id: not null } reference
            && _typeReferences.TryGet(reference.Reference.Id, out var existingReference)
        )
        {
            generatedTypeReference = existingReference;
            return true;
        }

        generatedTypeReference = null!;
        return false;
    }
}
