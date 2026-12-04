namespace Rubblework.OpenApi.Generation.Format;

internal sealed class PrefixedGeneratedTypeNamePolicy(string prefix) : IGeneratedTypeNamePolicy
{
    public string Format(string declaredTypeName) => $"{prefix}{declaredTypeName}";
}
