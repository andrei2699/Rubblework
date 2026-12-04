using Microsoft.OpenApi;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed class RecordSchemaGenerator(SchemaGenerator schemaGenerator) : ISchemaTypeGenerator
{
    public bool CanGenerate(IOpenApiSchema schema)
    {
        return SchemaTypeGeneration.IsType(schema, JsonSchemaType.Object)
            || (schema.Type is null && schema.Properties is not null);
    }

    public GeneratedTypeGenerationResult Generate(
        string generatedTypeName,
        IOpenApiSchema schema,
        SchemaGenerationMode mode
    )
    {
        var isNullable = SchemaTypeGeneration.IsNullable(schema);
        var dependencies = new List<GeneratedTypeReference>();

        if (
            schema.AdditionalProperties is not null
            || schema.PatternProperties is not null
            || schema.Properties is null
        )
        {
            if (schema.AdditionalProperties is not null)
            {
                var valueTypes = schemaGenerator.Generate(
                    generatedTypeName,
                    schema.AdditionalProperties,
                    mode
                );
                dependencies.AddRange(valueTypes.AllReferences);

                return new GeneratedTypeGenerationResult(
                    GeneratedTypeReference.FromResolved(
                        new Dictionary(valueTypes.TypeReference, isNullable)
                    ),
                    dependencies
                );
            }

            var valueType = GeneratedTypeReference.FromResolved(new Primitive("object", true));
            return new GeneratedTypeGenerationResult(
                GeneratedTypeReference.FromResolved(new Dictionary(valueType, isNullable)),
                [valueType]
            );
        }

        var parameters = new List<Parameter>();
        var constants = new List<Constant>();
        var properties = schema.Properties ?? new Dictionary<string, IOpenApiSchema>();

        foreach (var property in properties)
        {
            var parameterName = property.Key;
            var parameterSchema = property.Value;
            var deprecatedMessage = parameterSchema.Deprecated
                ? parameterSchema.Description ?? ""
                : null;

            if (parameterSchema.Const is not null)
            {
                constants.Add(
                    new Constant(parameterName, parameterSchema.Const, deprecatedMessage)
                );
                continue;
            }

            var types = schemaGenerator.Generate(
                $"{generatedTypeName}_{parameterName}",
                parameterSchema,
                SchemaGenerationMode.IncludeDiscriminator
            );
            dependencies.AddRange(types.AllReferences);

            parameters.Add(
                new Parameter(
                    parameterName,
                    types.TypeReference,
                    false,
                    parameterSchema.Default,
                    deprecatedMessage,
                    ParameterSerializationStyle.Form,
                    false,
                    false
                )
            );
        }

        var polymorphicInfo =
            mode == SchemaGenerationMode.IncludeDiscriminator
                ? SchemaPolymorphism.GetPolymorphicInfo(schema.Discriminator)
                : null;

        dependencies.AddRange(polymorphicInfo?.Subtypes ?? []);

        return new GeneratedTypeGenerationResult(
            GeneratedTypeReference.FromResolved(
                new Record(generatedTypeName, isNullable, parameters, constants, polymorphicInfo)
            ),
            dependencies
        );
    }
}
