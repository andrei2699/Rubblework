using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Array(GeneratedType WrappedType, bool IsWrappedNullable)
    : IGeneratedType,
        ICodeFormatter
{
    public CodeSnippet Format()
    {
        return CodeSnippet
            .FromString("global::System.Collections.Generic.List")
            .WithIdentifier(WrappedType, IsWrappedNullable)
            .WithString(">");
    }

    public string GetTypeName()
    {
        return IsWrappedNullable
            ? $"global::System.Collections.Generic.List<{WrappedType.GetTypeName()}?>"
            : $"global::System.Collections.Generic.List<{WrappedType.GetTypeName()}>";
    }
}
