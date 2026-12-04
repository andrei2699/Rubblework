namespace Rubblework.OpenApi.Generation.Context;

internal sealed record PolymorphicInfo(
    string DiscriminatorPropertyName,
    Dictionary<string, GeneratedTypeReference> DiscriminatorMapping
)
{
    public List<GeneratedTypeReference> Subtypes => [.. DiscriminatorMapping.Values];
}
