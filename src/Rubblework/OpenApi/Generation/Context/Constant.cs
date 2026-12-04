using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Constant(string Name, string Value, string? DeprecatedMessage)
    : RecordField(Name, DeprecatedMessage)
{
    public override CodeSnippet Format(
        IGeneratedTypeLookup context,
        string? obsoleteAttributeTarget
    )
    {
        return GetDeprecatedAttributeSnippetIfNeeded(obsoleteAttributeTarget)
            .WithString("public const string ")
            .WithIdentifier(GetNormalizedName())
            .WithString($" = \"{Value}\";");
    }
}
