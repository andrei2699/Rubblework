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
        foreach (var reference in _typeReferences.References)
        {
            if (
                reference
                is not GeneratedTypeReference.ResolvedType
                {
                    Type: Record { PolymorphicInfo: not null } parentRecord
                }
            )
            {
                continue;
            }

            foreach (
                var subTypeResolved in parentRecord.PolymorphicInfo.Subtypes.Select(
                    generatedTypeReference =>
                    {
                        if (!_typeReferences.TryGet(generatedTypeReference.Name, out var subtype))
                        {
                            throw new InvalidOperationException(
                                $"Unresolved type reference for type {generatedTypeReference.Name}"
                            );
                        }

                        return subtype;
                    }
                )
            )
            {
                if (
                    subTypeResolved is GeneratedTypeReference.ResolvedType
                    {
                        Type: Record subTypeRecord
                    }
                )
                {
                    subTypeRecord.BaseRecord = parentRecord;
                }
            }
        }

        foreach (var reference in _typeReferences.References)
        {
            if (
                reference
                is not GeneratedTypeReference.ResolvedType
                {
                    Type: Record { BaseRecord.PolymorphicInfo: not null } subTypeRecord
                }
            )
            {
                continue;
            }

            AddImplicitDiscriminatorMapping(
                subTypeRecord.BaseRecord.PolymorphicInfo,
                subTypeRecord.Name
            );
        }
    }

    private static void AddImplicitDiscriminatorMapping(
        PolymorphicInfo polymorphicInfo,
        string subtypeName
    )
    {
        if (
            polymorphicInfo.DiscriminatorMapping.ContainsKey(subtypeName)
            || polymorphicInfo.DiscriminatorMapping.Values.Any(r => r.Name == subtypeName)
        )
        {
            return;
        }

        polymorphicInfo.DiscriminatorMapping.Add(
            subtypeName,
            new GeneratedTypeReference.Reference { Name = subtypeName, IsNullable = false }
        );
    }
}
