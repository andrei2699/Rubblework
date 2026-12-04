namespace Rubblework.OpenApi.Generation.Context;

internal sealed class GeneratedTypeReferenceRegistry
{
    private readonly Dictionary<string, GeneratedTypeReference> _references = new();

    public IEnumerable<GeneratedTypeReference> References => _references.Values;

    public Dictionary<string, GeneratedType> GetResolvedTypes()
    {
        var resolvedTypes = new Dictionary<string, GeneratedType>();

        foreach (var pair in _references)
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

    public void Register(GeneratedTypeReference reference)
    {
        if (
            !_references.TryGetValue(reference.Name, out var existingReference)
            || (
                existingReference is not GeneratedTypeReference.ResolvedType
                && reference is not GeneratedTypeReference.Reference
            )
        )
        {
            _references[reference.Name] = reference;
        }
    }

    public bool TryGet(string name, out GeneratedTypeReference reference)
    {
        return _references.TryGetValue(name, out reference!);
    }

    public void ResolveReferences()
    {
        foreach (var reference in _references.Values)
        {
            ResolveReference(reference);
        }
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
                    .References.Select(ResolveRegisteredReference)
                    .Where(r => r is Record)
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
                _references[reference.Name] = resolvedRecord;

                return resolvedRecord;
            }
            case GeneratedTypeReference.AnyOfReference anyOfReference:
            {
                var uniqueTypesForUnion = anyOfReference
                    .References.Select(ResolveRegisteredReference)
                    .GroupBy(r => r.GetTypeName())
                    .Select(g => g.First())
                    .Select(GeneratedTypeReference.FromResolved)
                    .Cast<GeneratedTypeReference>()
                    .ToList();

                var resolvedUnion = GeneratedTypeReference.FromResolved(
                    new Union(reference.Name, reference.IsNullable, uniqueTypesForUnion)
                );
                _references[reference.Name] = resolvedUnion;
                return resolvedUnion;
            }
            case GeneratedTypeReference.ResolvedType resolvedType:
                return resolvedType;
        }

        throw new InvalidOperationException($"Unresolved type reference for {reference.Name}");
    }

    private GeneratedType ResolveRegisteredReference(GeneratedTypeReference reference)
    {
        if (!_references.TryGetValue(reference.Name, out var registeredReference))
        {
            throw new InvalidOperationException(
                $"Unresolved type reference for type {reference.Name}"
            );
        }

        return ResolveReference(registeredReference).Type;
    }
}
