namespace Rubblework.OpenApi.Generation.Context;

internal static class GenerationUtils
{
    internal static string? GetObsoleteAttribute(string? deprecatedMessage, string? applyOnHint)
    {
        if (deprecatedMessage is null)
        {
            return null;
        }

        var applyOnPrefix = string.IsNullOrEmpty(applyOnHint) ? "" : $"{applyOnHint}: ";

        return string.IsNullOrEmpty(deprecatedMessage)
            ? $"[{applyOnPrefix}global::System.ObsoleteAttribute]"
            : $"[{applyOnPrefix}global::System.ObsoleteAttribute(\"{deprecatedMessage}\")]";
    }
}
