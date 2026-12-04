using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Array(
    GeneratedTypeReference WrappedTypeReference,
    bool IsNullable,
    bool UniqueElements
) : GeneratedType(IsNullable), ICodeFormatter
{
    public CodeSnippet Format(IGeneratedTypeLookup context)
    {
        var wrappedType = context[WrappedTypeReference.Name] with
        {
            IsNullable =
                context[WrappedTypeReference.Name].IsNullable || WrappedTypeReference.IsNullable,
        };

        return CodeSnippet
            .FromString($"{GetCollectionType()}<")
            .WithTypeReference(wrappedType)
            .WithString(">");
    }

    public override string GetTypeName()
    {
        return $"{GetCollectionType()}<{WrappedTypeReference.Name}>";
    }

    private string GetCollectionType()
    {
        return UniqueElements
            ? "global::System.Collections.Generic.HashSet"
            : "global::System.Collections.Generic.List";
    }
}
