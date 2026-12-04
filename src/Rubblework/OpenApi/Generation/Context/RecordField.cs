using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal closed record RecordField(string Name, string? DeprecatedMessage)
{
    public abstract CodeSnippet Format(
        IGeneratedTypeLookup context,
        string? obsoleteAttributeTarget
    );

    public string GetNormalizedName()
    {
        return GenerationUtils.GetNormalizedName(Name);
    }

    protected CodeSnippet GetDeprecatedAttributeSnippetIfNeeded(string? obsoleteAttributeTarget)
    {
        var obsoleteAttribute = GenerationUtils.GetObsoleteAttribute(
            DeprecatedMessage,
            obsoleteAttributeTarget
        );

        return obsoleteAttribute is not null
            ? CodeSnippet.FromString(obsoleteAttribute)
            : CodeSnippet.FromString("");
    }
}
