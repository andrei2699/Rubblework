using Microsoft.OpenApi;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed class CompositionSchemaGenerator(SchemaGenerator schemaGenerator)
    : ISchemaTypeGenerator
{
    public bool CanGenerate(IOpenApiSchema schema)
    {
        return schema.OneOf is not null || schema.AnyOf is not null || schema.AllOf is not null;
    }

    public GeneratedTypeGenerationResult Generate(
        string generatedTypeName,
        IOpenApiSchema schema,
        SchemaGenerationMode mode
    )
    {
        if (schema.OneOf is not null)
        {
            return GenerateUnions(
                generatedTypeName,
                schema.OneOf,
                false,
                mode == SchemaGenerationMode.IncludeDiscriminator ? schema.Discriminator : null
            );
        }

        if (schema.AnyOf is not null)
        {
            return GenerateUnions(generatedTypeName, schema.AnyOf, false, null);
        }

        return GenerateAllOf(generatedTypeName, schema.AllOf!);
    }

    private GeneratedTypeGenerationResult GenerateUnions(
        string generatedTypeName,
        IList<IOpenApiSchema> variants,
        bool isNullable,
        OpenApiDiscriminator? discriminator
    )
    {
        var dependencies = new List<GeneratedTypeReference>();
        var firstLevelTypeReferences = new List<GeneratedTypeReference>();

        for (var index = 0; index < variants.Count; index++)
        {
            var variant = variants[index];
            GeneratedTypeGenerationResult types;

            if (variant is OpenApiSchemaReference reference)
            {
                types = new GeneratedTypeGenerationResult(
                    SchemaPolymorphism.GetReferenceFromSchemaReference(reference, isNullable),
                    []
                );
            }
            else
            {
                types = schemaGenerator.Generate(
                    $"{generatedTypeName}_Union_{index}",
                    variant,
                    SchemaGenerationMode.IncludeDiscriminator
                );
            }

            firstLevelTypeReferences.Add(types.TypeReference);
            dependencies.AddRange(types.AllReferences);
        }

        var uniqueTypesForUnion = firstLevelTypeReferences
            .GroupBy(r => r.Name)
            .Select(g => g.First())
            .ToList();

        if (discriminator is null)
        {
            return new GeneratedTypeGenerationResult(
                new GeneratedTypeReference.AnyOfReference
                {
                    Name = generatedTypeName,
                    IsNullable = isNullable,
                    References = uniqueTypesForUnion,
                },
                dependencies
            );
        }

        var polymorphicInfo = SchemaPolymorphism.GetPolymorphicInfo(discriminator)!;

        foreach (var variant in variants.OfType<OpenApiSchemaReference>())
        {
            var subtypeName = variant.Reference.Id;
            if (subtypeName is not null)
            {
                SchemaPolymorphism.AddImplicitDiscriminatorMapping(polymorphicInfo, subtypeName);
            }
        }

        dependencies.AddRange(polymorphicInfo.Subtypes);

        return new GeneratedTypeGenerationResult(
            GeneratedTypeReference.FromResolved(
                new Record(generatedTypeName, isNullable, [], [], polymorphicInfo)
            ),
            dependencies
        );
    }

    private GeneratedTypeGenerationResult GenerateAllOf(
        string generatedTypeName,
        IList<IOpenApiSchema> variants
    )
    {
        var dependencies = new List<GeneratedTypeReference>();
        var allOfReferences = new List<GeneratedTypeReference>();
        var polymorphicInfo = variants
            .Where(variant => variant is not OpenApiSchemaReference)
            .Select(variant => SchemaPolymorphism.GetPolymorphicInfo(variant.Discriminator))
            .FirstOrDefault(info => info is not null);

        for (var index = 0; index < variants.Count; index++)
        {
            var variant = variants[index];
            GeneratedTypeGenerationResult references;

            if (variant is OpenApiSchemaReference reference)
            {
                references = new GeneratedTypeGenerationResult(
                    SchemaPolymorphism.GetReferenceFromSchemaReference(reference, false),
                    []
                );
            }
            else
            {
                references = schemaGenerator.Generate(
                    $"{generatedTypeName}_AllOf_{index}",
                    variant,
                    SchemaGenerationMode.ExcludeDiscriminator
                );
            }

            dependencies.AddRange(references.AllReferences);
            allOfReferences.Add(references.TypeReference);
        }

        return new GeneratedTypeGenerationResult(
            new GeneratedTypeReference.AllOfReference
            {
                Name = generatedTypeName,
                IsNullable = false,
                References = allOfReferences,
                PolymorphicInfo = polymorphicInfo,
            },
            dependencies
        );
    }
}
