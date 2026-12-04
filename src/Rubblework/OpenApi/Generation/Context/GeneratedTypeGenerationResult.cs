namespace Rubblework.OpenApi.Generation.Context;

internal sealed record GeneratedTypeGenerationResult(
    GeneratedTypeReference TypeReference,
    List<GeneratedTypeReference> Dependencies
)
{
    public List<GeneratedTypeReference> AllReferences => [.. Dependencies, TypeReference];
}
