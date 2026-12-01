using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Array(GeneratedType WrappedType, bool IsWrappedNullable, bool UniqueElements)
    : IGeneratedType,
        ICodeFormatter
{
    public CodeSnippet Format()
    {
        return CodeSnippet
            .FromString($"{GetCollectionType()}<")
            .WithIdentifier(WrappedType, IsWrappedNullable)
            .WithString(">");
    }

    public string GetTypeName()
    {
        return IsWrappedNullable
            ? $"{GetCollectionType()}<{WrappedType.GetTypeName()}?>"
            : $"{GetCollectionType()}<{WrappedType.GetTypeName()}>";
    }

    private string GetCollectionType()
    {
        return UniqueElements
            ? "global::System.Collections.Generic.HashSet"
            : "global::System.Collections.Generic.List";
    }
}
