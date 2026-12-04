using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Dictionary(GeneratedTypeReference WrappedTypeReference, bool IsNullable)
    : GeneratedType(IsNullable),
        ICodeFormatter
{
    public override string GetTypeName()
    {
        return $"{GetCollectionType()}<{GetKeyType().GetTypeName()}, {WrappedTypeReference.Name}>";
    }

    public CodeSnippet Format(IGeneratedTypeLookup context)
    {
        var wrappedType = context[WrappedTypeReference.Name] with
        {
            IsNullable =
                context[WrappedTypeReference.Name].IsNullable || WrappedTypeReference.IsNullable,
        };

        return CodeSnippet
            .FromString($"{GetCollectionType()}<")
            .WithTypeReference(GetKeyType())
            .WithString(", ")
            .WithTypeReference(wrappedType)
            .WithString(">");
    }

    private static Primitive GetKeyType()
    {
        return new Primitive("string", false);
    }

    private static string GetCollectionType()
    {
        return "global::System.Collections.Generic.Dictionary";
    }
}
