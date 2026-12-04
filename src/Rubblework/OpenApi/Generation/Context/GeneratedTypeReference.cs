namespace Rubblework.OpenApi.Generation.Context;

internal closed class GeneratedTypeReference
{
    public required string Name { get; init; }
    public required bool IsNullable { get; init; }

    internal static ResolvedType FromResolved(GeneratedType generatedType)
    {
        return new ResolvedType
        {
            Name = generatedType.GetTypeName(),
            IsNullable = generatedType.IsNullable,
            Type = generatedType,
        };
    }

    internal sealed class Reference : GeneratedTypeReference;

    internal sealed class AllOfReference : GeneratedTypeReference
    {
        public List<GeneratedTypeReference> References { get; init; } = [];
        public PolymorphicInfo? PolymorphicInfo { get; init; }
    }

    internal sealed class AnyOfReference : GeneratedTypeReference
    {
        public List<GeneratedTypeReference> References { get; init; } = [];
    }

    internal sealed class ResolvedType : GeneratedTypeReference
    {
        public required GeneratedType Type { get; init; }
    }
}
