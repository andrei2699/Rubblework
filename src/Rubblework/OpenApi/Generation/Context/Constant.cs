using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Constant(string Name, string Value, string? DeprecatedMessage)
    : RecordField(Name, DeprecatedMessage)
{
    public override CodeSnippet Format(GeneratedType? ownerType)
    {
        return GetDeprecatedAttributeSnippetIfNeeded(ownerType)
            .WithString($"public const string {GetNormalizedName()} = \"{Value}\";");
    }
}
