using Microsoft.OpenApi;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed class GenerationContext
{
    private readonly GeneratedTypeReferenceRegistry _typeReferences = new();
    private readonly List<Method> _methods = [];
    private readonly SchemaGenerator _schemaGenerator;

    public GenerationContext()
    {
        _schemaGenerator = new SchemaGenerator(_typeReferences);
    }

    public List<Method> GetMethods() => _methods;

    public Dictionary<string, GeneratedType> GetResolvedTypes() =>
        _typeReferences.GetResolvedTypes();

    public void ResolveReferences()
    {
        _typeReferences.ResolveReferences();
        UpdateBaseRecord();
    }

    public void AddMethod(Method method)
    {
        _methods.Add(method);

        foreach (var reference in method.GetAllGeneratedTypes())
        {
            _typeReferences.Register(reference);
        }
    }

    public void AddComponent(string componentName, IOpenApiSchema schema)
    {
        if (
            (
                SchemaTypeGeneration.IsType(schema, JsonSchemaType.Object)
                || (schema.Type is null && schema.Properties is not null)
            )
            && schema.Properties is not null
            && schema.AdditionalProperties is null
        )
        {
            _typeReferences.Register(
                new GeneratedTypeReference.Reference
                {
                    Name = componentName,
                    IsNullable = SchemaTypeGeneration.IsNullable(schema),
                }
            );
        }

        _schemaGenerator.Generate(componentName, schema, SchemaGenerationMode.IncludeDiscriminator);
    }

    public GeneratedTypeReference GetOrGenerateTypeReference(
        string generatedTypeName,
        IOpenApiSchema schema
    )
    {
        return _schemaGenerator
            .Generate(generatedTypeName, schema, SchemaGenerationMode.IncludeDiscriminator)
            .TypeReference;
    }

    private void UpdateBaseRecord()
    {
        SetBaseRecordsFromDiscriminators();
        AddImplicitDiscriminatorMappings();
    }

    private void SetBaseRecordsFromDiscriminators()
    {
        foreach (var reference in _typeReferences.References)
        {
            if (!TryGetPolymorphicRecord(reference, out var parentRecord))
            {
                continue;
            }

            foreach (
                var subtype in parentRecord.PolymorphicInfo!.Subtypes.Select(subtypeReference =>
                    GetRegisteredTypeReference(subtypeReference.Name)
                )
            )
            {
                if (subtype is GeneratedTypeReference.ResolvedType { Type: Record subtypeRecord })
                {
                    subtypeRecord.BaseRecord = parentRecord;
                }
            }
        }
    }

    private void AddImplicitDiscriminatorMappings()
    {
        foreach (var reference in _typeReferences.References)
        {
            if (
                reference
                is not GeneratedTypeReference.ResolvedType
                {
                    Type: Record { BaseRecord.PolymorphicInfo: not null } subtypeRecord
                }
            )
            {
                continue;
            }

            SchemaPolymorphism.AddImplicitDiscriminatorMapping(
                subtypeRecord.BaseRecord.PolymorphicInfo,
                subtypeRecord.Name
            );
        }
    }

    private GeneratedTypeReference GetRegisteredTypeReference(string name)
    {
        if (_typeReferences.TryGet(name, out var reference))
        {
            return reference;
        }

        throw new InvalidOperationException($"Unresolved type reference for type {name}");
    }

    private static bool TryGetPolymorphicRecord(GeneratedTypeReference reference, out Record record)
    {
        if (
            reference is GeneratedTypeReference.ResolvedType
            {
                Type: Record { PolymorphicInfo: not null } polymorphicRecord
            }
        )
        {
            record = polymorphicRecord;
            return true;
        }

        record = null!;
        return false;
    }
}
