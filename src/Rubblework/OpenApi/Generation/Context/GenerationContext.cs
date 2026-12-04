using Microsoft.OpenApi;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed class GenerationContext
{
    private readonly Dictionary<string, GeneratedTypeReference> _generatedTypeReferences = new();
    private readonly List<Method> _methods = [];
    private readonly SchemaGenerator _schemaGenerator;

    public GenerationContext()
    {
        _schemaGenerator = new SchemaGenerator(this);
    }

    public List<Method> GetMethods() => _methods;

    public Dictionary<string, GeneratedType> GetResolvedTypes()
    {
        var resolvedTypes = new Dictionary<string, GeneratedType>();

        foreach (var pair in _generatedTypeReferences)
        {
            if (pair.Value is not GeneratedTypeReference.ResolvedType resolvedType)
            {
                throw new InvalidOperationException(
                    $"Unresolved type reference for  {pair.Value.Name}"
                );
            }

            resolvedTypes[pair.Key] = resolvedType.Type;
        }

        return resolvedTypes;
    }

    public void ResolveReferences()
    {
        foreach (var reference in _generatedTypeReferences.Values)
        {
            ResolveReference(reference);
        }

        UpdateBaseRecord();
    }

    public void AddMethod(Method method)
    {
        _methods.Add(method);

        BackfillTypes(method.GetAllGeneratedTypes());
    }

    public void AddComponent(string componentName, IOpenApiSchema schema)
    {
        var generatedTypes = _schemaGenerator.Generate(
            componentName,
            schema,
            SchemaGenerationMode.IncludeDiscriminator
        );

        foreach (var reference in generatedTypes.AllReferences)
        {
            AddTypeReference(reference);
        }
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

    internal bool TryGetGeneratedTypeReference(
        string name,
        out GeneratedTypeReference generatedTypeReference
    )
    {
        return _generatedTypeReferences.TryGetValue(name, out generatedTypeReference!);
    }

    private GeneratedTypeReference.ResolvedType ResolveReference(GeneratedTypeReference reference)
    {
        switch (reference)
        {
            case GeneratedTypeReference.AllOfReference allOfReference:
            {
                var references = allOfReference
                    .References.Where(r => r is GeneratedTypeReference.Reference)
                    .ToList();

                var allRecords = allOfReference
                    .References.Select(r =>
                    {
                        if (
                            !_generatedTypeReferences.TryGetValue(r.Name, out var existingReference)
                        )
                        {
                            throw new InvalidOperationException(
                                $"Unresolved type reference for type {r.Name}"
                            );
                        }

                        return ResolveReference(existingReference).Type;
                    })
                    .Where(r => r is Record)
                    .Select(r => r!)
                    .Cast<Record>()
                    .ToList();
                var referencedRecord =
                    references.Count == 1
                        ? allRecords.FirstOrDefault(r => r.Name == references[0].Name)
                        : null;
                var baseRecord = referencedRecord?.PolymorphicInfo is not null
                    ? referencedRecord
                    : null;

                var parameters = allRecords
                    .SelectMany(r => r.Parameters)
                    .GroupBy(p => p.Name)
                    .Select(g => g.First())
                    .ToList();
                var constants = allRecords
                    .SelectMany(r => r.Constants)
                    .GroupBy(c => c.Name)
                    .Select(g => g.First())
                    .ToList();

                var resolvedRecord = GeneratedTypeReference.FromResolved(
                    new Record(
                        reference.Name,
                        reference.IsNullable,
                        parameters,
                        constants,
                        allOfReference.PolymorphicInfo
                    )
                    {
                        BaseRecord = baseRecord,
                    }
                );
                _generatedTypeReferences[reference.Name] = resolvedRecord;

                return resolvedRecord;
            }
            case GeneratedTypeReference.AnyOfReference anyOfReference:
            {
                var uniqueTypesForUnion = anyOfReference
                    .References.Select(r =>
                    {
                        if (
                            !_generatedTypeReferences.TryGetValue(r.Name, out var existingReference)
                        )
                        {
                            throw new InvalidOperationException(
                                $"Unresolved type reference for type {r.Name}"
                            );
                        }

                        return ResolveReference(existingReference);
                    })
                    .GroupBy(r => r.Name)
                    .Select(g => g.First())
                    .Cast<GeneratedTypeReference>()
                    .ToList();

                var resolvedUnion = GeneratedTypeReference.FromResolved(
                    new Union(reference.Name, reference.IsNullable, uniqueTypesForUnion)
                );
                _generatedTypeReferences[reference.Name] = resolvedUnion;
                return resolvedUnion;
            }

            case GeneratedTypeReference.ResolvedType resolvedType:
                return resolvedType;
        }

        throw new InvalidOperationException($"Unresolved type reference for {reference.Name}");
    }

    private void BackfillTypes(IEnumerable<GeneratedTypeReference> generatedTypeReferences)
    {
        foreach (var reference in generatedTypeReferences)
        {
            switch (reference)
            {
                case GeneratedTypeReference.AllOfReference allOfReference:
                    AddTypeReference(allOfReference);
                    foreach (var typeReference in allOfReference.References)
                    {
                        AddTypeReference(typeReference);
                    }
                    break;
                case GeneratedTypeReference.AnyOfReference anyOfReference:
                    AddTypeReference(anyOfReference);
                    foreach (var typeReference in anyOfReference.References)
                    {
                        AddTypeReference(typeReference);
                    }
                    break;
                case GeneratedTypeReference.ResolvedType resolvedType:
                    AddTypeReference(reference);

                    switch (resolvedType.Type)
                    {
                        case Record record:
                            BackfillRecordParameterTypes(record);
                            break;
                        case Union union:
                            BackfillUnionTypes(union);
                            break;
                    }
                    break;
            }
        }
    }

    private void BackfillUnionTypes(Union union)
    {
        foreach (var reference in union.TypeReferences)
        {
            AddTypeReference(reference);
        }
    }

    private void BackfillRecordParameterTypes(Record record)
    {
        foreach (var recordParameter in record.Parameters)
        {
            AddTypeReference(recordParameter.TypeReference);
        }
    }

    private void AddTypeReference(GeneratedTypeReference reference)
    {
        var references = AddWrappedTypeReferences(reference);

        foreach (var @ref in references)
        {
            if (
                !_generatedTypeReferences.TryGetValue(@ref.Name, out var existingRef)
                || (
                    existingRef is not GeneratedTypeReference.ResolvedType
                    && @ref is not GeneratedTypeReference.Reference
                )
            )
            {
                _generatedTypeReferences[@ref.Name] = @ref;
            }
        }
    }

    private static List<GeneratedTypeReference> AddWrappedTypeReferences(
        GeneratedTypeReference reference
    )
    {
        List<GeneratedTypeReference> references = [reference];

        if (reference is not GeneratedTypeReference.ResolvedType resolvedType)
        {
            switch (reference)
            {
                case GeneratedTypeReference.AllOfReference allOfReference:
                    references.AddRange(allOfReference.References);
                    break;
                case GeneratedTypeReference.AnyOfReference anyOfReference:
                    references.AddRange(anyOfReference.References);
                    break;
            }

            return references;
        }

        switch (resolvedType.Type)
        {
            case Array array:
                references.Add(array.WrappedTypeReference);
                break;
            case Dictionary dictionary:
                references.Add(dictionary.WrappedTypeReference);
                break;
            case Record record:
                references.AddRange(
                    record.Parameters.SelectMany(p => AddWrappedTypeReferences(p.TypeReference))
                );
                break;
            case Union union:
                references.AddRange(union.TypeReferences);
                break;
        }

        return references;
    }

    private void UpdateBaseRecord()
    {
        foreach (var reference in _generatedTypeReferences.Values)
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
                    generatedTypeReference => _generatedTypeReferences[generatedTypeReference.Name]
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

        foreach (var reference in _generatedTypeReferences.Values)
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
