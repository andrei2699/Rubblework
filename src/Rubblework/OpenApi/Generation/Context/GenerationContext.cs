using Microsoft.OpenApi;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed class GenerationContext
{
    private readonly Dictionary<string, GeneratedTypeReference> _generatedTypeReferences = new();
    private readonly List<Method> _methods = [];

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
        var generatedReferences = GetOrGenerateTypeReferences(componentName, schema, true);

        foreach (var reference in generatedReferences)
        {
            AddTypeReference(reference);
        }
    }

    public GeneratedTypeReference GetOrGenerateTypeReference(
        string generatedTypeName,
        IOpenApiSchema schema
    )
    {
        return GetOrGenerateTypeReferences(generatedTypeName, schema, true).Last();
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
            {
                return resolvedType;
            }
        }

        throw new InvalidOperationException($"Unresolved type reference for {reference.Name}");
    }

    private List<GeneratedTypeReference> GetOrGenerateTypeReferences(
        string generatedTypeName,
        IOpenApiSchema schema,
        bool includeDiscriminator
    )
    {
        if (TryGetExistingGeneratedType(schema, out var existingType))
        {
            return [existingType];
        }

        if (schema.OneOf is not null)
        {
            return GenerateUnions(
                generatedTypeName,
                schema.OneOf,
                false,
                includeDiscriminator ? schema.Discriminator : null
            );
        }

        if (schema.AnyOf is not null)
        {
            return GenerateUnions(generatedTypeName, schema.AnyOf, false, null);
        }

        if (schema.AllOf is not null)
        {
            return GenerateAllOf(generatedTypeName, schema.AllOf);
        }

        var isNullable =
            schema.Type is not null && (schema.Type & JsonSchemaType.Null) == JsonSchemaType.Null;

        var schemaType = schema.Type;
        if (isNullable)
        {
            schemaType &= ~JsonSchemaType.Null;
        }

        return schemaType switch
        {
            JsonSchemaType.Boolean =>
            [
                GeneratedTypeReference.FromResolved(new Primitive("bool", isNullable)),
            ],
            JsonSchemaType.Integer =>
            [
                GeneratedTypeReference.FromResolved(
                    new Primitive(GetIntegerType(schema.Format), isNullable)
                ),
            ],
            JsonSchemaType.Number =>
            [
                GeneratedTypeReference.FromResolved(
                    new Primitive(GetNumberType(schema.Format), isNullable)
                ),
            ],
            JsonSchemaType.String =>
            [
                GeneratedTypeReference.FromResolved(
                    new Primitive(GetStringType(schema.Format), isNullable)
                ),
            ],
            JsonSchemaType.Array => GetOrGenerateArrayType(generatedTypeName, schema, isNullable),
            JsonSchemaType.Object => GetOrGenerateRecordType(
                generatedTypeName,
                schema,
                isNullable,
                includeDiscriminator
            ),
            null when schema.Properties is not null => GetOrGenerateRecordType(
                generatedTypeName,
                schema,
                isNullable,
                includeDiscriminator
            ),
            null or JsonSchemaType.Null =>
            [
                GeneratedTypeReference.FromResolved(new Primitive("object", true)),
            ],
            _ => throw new ArgumentOutOfRangeException(),
        };
    }

    private List<GeneratedTypeReference> GetOrGenerateRecordType(
        string generatedTypeName,
        IOpenApiSchema schema,
        bool isNullable,
        bool includeDiscriminator
    )
    {
        var generatedTypes = new List<GeneratedTypeReference>();

        if (
            schema.AdditionalProperties is not null
            || schema.PatternProperties is not null
            || schema.Properties is null
        )
        {
            if (schema.AdditionalProperties is not null)
            {
                var valueTypes = GetOrGenerateTypeReferences(
                    generatedTypeName,
                    schema.AdditionalProperties,
                    includeDiscriminator
                );
                generatedTypes.AddRange(valueTypes);

                generatedTypes.Add(
                    GeneratedTypeReference.FromResolved(
                        new Dictionary(valueTypes.Last(), isNullable)
                    )
                );
                return generatedTypes;
            }

            generatedTypes.Add(
                GeneratedTypeReference.FromResolved(
                    new Dictionary(
                        GeneratedTypeReference.FromResolved(new Primitive("object", true)),
                        isNullable
                    )
                )
            );

            return generatedTypes;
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
            }
            else
            {
                var types = GetOrGenerateTypeReferences(
                    $"{generatedTypeName}_{parameterName}",
                    parameterSchema,
                    true
                );

                generatedTypes.AddRange(types);

                parameters.Add(
                    new Parameter(
                        parameterName,
                        types.Last(),
                        false,
                        parameterSchema.Default,
                        deprecatedMessage
                    )
                );
            }
        }

        var polymorphicInfo = includeDiscriminator
            ? GetPolymorphicInfo(schema.Discriminator)
            : null;

        generatedTypes.AddRange(polymorphicInfo?.Subtypes ?? []);

        generatedTypes.Add(
            GeneratedTypeReference.FromResolved(
                new Record(generatedTypeName, isNullable, parameters, constants, polymorphicInfo)
            )
        );
        return generatedTypes;
    }

    private List<GeneratedTypeReference> GetOrGenerateArrayType(
        string generatedTypeName,
        IOpenApiSchema schema,
        bool isNullable
    )
    {
        if (schema.Items is null)
        {
            return
            [
                GeneratedTypeReference.FromResolved(
                    new Array(
                        GeneratedTypeReference.FromResolved(new Primitive("object", true)),
                        isNullable,
                        schema.UniqueItems ?? false
                    )
                ),
            ];
        }

        var generatedItemTypes = GetOrGenerateTypeReferences(generatedTypeName, schema.Items, true);

        var itemType = generatedItemTypes.Last();

        generatedItemTypes.Add(
            GeneratedTypeReference.FromResolved(
                new Array(itemType, isNullable, schema.UniqueItems ?? false)
            )
        );

        return generatedItemTypes;
    }

    private List<GeneratedTypeReference> GenerateUnions(
        string generatedTypeName,
        IList<IOpenApiSchema> oneOfVariants,
        bool isNullable,
        OpenApiDiscriminator? discriminator
    )
    {
        // TODO: handle nullable combinations
        var generatedTypesReferences = new List<GeneratedTypeReference>();
        var firstLevelTypeReferences = new List<GeneratedTypeReference>();

        for (var index = 0; index < oneOfVariants.Count; index++)
        {
            var oneOf = oneOfVariants[index];
            List<GeneratedTypeReference> types;
            if (oneOf is OpenApiSchemaReference reference)
            {
                types = [GetReferenceFromSchemaReference(reference, isNullable)];
            }
            else
            {
                types = GetOrGenerateTypeReferences(
                    $"{generatedTypeName}_Union_{index}",
                    oneOf,
                    true
                );
            }

            firstLevelTypeReferences.Add(types.Last());
            generatedTypesReferences.AddRange(types);
        }

        var uniqueTypesForUnion = firstLevelTypeReferences
            .GroupBy(r => r.Name)
            .Select(g => g.First())
            .ToList();

        if (discriminator is null)
        {
            return
            [
                .. generatedTypesReferences,
                new GeneratedTypeReference.AnyOfReference
                {
                    Name = generatedTypeName,
                    IsNullable = isNullable,
                    References = uniqueTypesForUnion,
                },
            ];
        }

        var polymorphicInfo = GetPolymorphicInfo(discriminator)!;

        foreach (var variant in oneOfVariants.OfType<OpenApiSchemaReference>())
        {
            var subtypeName = variant.Reference.Id;
            if (subtypeName is null)
            {
                continue;
            }

            AddImplicitDiscriminatorMapping(polymorphicInfo, subtypeName);
        }

        return
        [
            .. generatedTypesReferences,
            .. polymorphicInfo.Subtypes,
            GeneratedTypeReference.FromResolved(
                new Record(generatedTypeName, isNullable, [], [], polymorphicInfo)
            ),
        ];
    }

    private List<GeneratedTypeReference> GenerateAllOf(
        string generatedTypeName,
        IList<IOpenApiSchema> allOfVariants
    )
    {
        var generatedTypeReferences = new List<GeneratedTypeReference>();
        var allOfReferences = new List<GeneratedTypeReference>();
        var polymorphicInfo = allOfVariants
            .Where(variant => variant is not OpenApiSchemaReference)
            .Select(variant => GetPolymorphicInfo(variant.Discriminator))
            .FirstOrDefault(info => info is not null);

        for (var index = 0; index < allOfVariants.Count; index++)
        {
            var allOf = allOfVariants[index];
            List<GeneratedTypeReference> references;

            if (allOf is OpenApiSchemaReference reference)
            {
                references = [GetReferenceFromSchemaReference(reference, false)];
            }
            else
            {
                references = GetOrGenerateTypeReferences(
                    $"{generatedTypeName}_AllOf_{index}",
                    allOf,
                    false
                );
            }

            generatedTypeReferences.AddRange(references);
            allOfReferences.Add(references.Last());
        }

        // TODO: handle null value in type with allOf,anyOf,oneOf
        return
        [
            .. generatedTypeReferences,
            new GeneratedTypeReference.AllOfReference
            {
                Name = generatedTypeName,
                IsNullable = false,
                References = allOfReferences,
                PolymorphicInfo = polymorphicInfo,
            },
        ];
    }

    private static GeneratedTypeReference GetReferenceFromSchemaReference(
        OpenApiSchemaReference reference,
        bool isNullable
    )
    {
        // TODO: what to do when id is missing?
        return new GeneratedTypeReference.Reference
        {
            Name = reference.Reference.Id ?? "TODO",
            IsNullable = isNullable,
        };
    }

    private static PolymorphicInfo? GetPolymorphicInfo(OpenApiDiscriminator? discriminator)
    {
        if (discriminator is null)
        {
            return null;
        }

        var mapping = discriminator.Mapping ?? new Dictionary<string, OpenApiSchemaReference>();

        var discriminatorMapping = mapping
            .Select(kvp =>
            {
                var subtypeName = kvp.Key;
                var subTypeReference = kvp.Value;

                return (
                    subtypeName,
                    subtypeRecord: GetReferenceFromSchemaReference(subTypeReference, false)
                );
            })
            .ToDictionary(t => t.subtypeName, t => t.subtypeRecord);

        return new PolymorphicInfo(discriminator.PropertyName ?? "TODO", discriminatorMapping);
    }

    private bool TryGetExistingGeneratedType(
        IOpenApiSchema schema,
        out GeneratedTypeReference generatedTypeReference
    )
    {
        if (
            schema is OpenApiSchemaReference { Reference.Id: not null } reference
            && _generatedTypeReferences.TryGetValue(
                reference.Reference.Id,
                out var existingReference
            )
        )
        {
            generatedTypeReference = existingReference;
            return true;
        }

        generatedTypeReference = null!;

        return false;
    }

    private void BackfillTypes(IEnumerable<GeneratedTypeReference> generatedTypeReferences)
    {
        foreach (var reference in generatedTypeReferences)
        {
            switch (reference)
            {
                case GeneratedTypeReference.AllOfReference allOfReference:
                    {
                        AddTypeReference(allOfReference);
                        foreach (var typeReference in allOfReference.References)
                        {
                            AddTypeReference(typeReference);
                        }
                    }
                    break;
                case GeneratedTypeReference.AnyOfReference anyOfReference:
                    {
                        AddTypeReference(anyOfReference);
                        foreach (var typeReference in anyOfReference.References)
                        {
                            AddTypeReference(typeReference);
                        }
                    }
                    break;
                case GeneratedTypeReference.ResolvedType resolvedType:
                    {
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
