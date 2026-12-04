using Rubblework.OpenApi.Generation.Context;
using Array = Rubblework.OpenApi.Generation.Context.Array;

namespace Rubblework.OpenApi.Generation.Format;

internal sealed class CodeSnippetWriter(string userGeneratedClassName) : ICodeSnippetRewriter
{
    public string Rewrite(FormattingContext context, GeneratedType generatedType)
    {
        return generatedType switch
        {
            Record or Union => $"{userGeneratedClassName}_{generatedType.GetTypeName()}",
            VoidType or Primitive => generatedType.GetTypeName(),
            Array array => Rewrite(context, array),
            Dictionary dictionary => Rewrite(context, dictionary),
        };
    }

    private string Rewrite(FormattingContext context, Array array)
    {
        var wrappedType = context.Context[array.WrappedTypeReference.Name];

        return wrappedType switch
        {
            Primitive or Array => array.GetTypeName(),
            _ => (
                array with
                {
                    WrappedTypeReference = GeneratedTypeReference.FromResolved(
                        new Primitive(
                            $"{userGeneratedClassName}_{wrappedType.GetTypeName()}",
                            wrappedType.IsNullable
                        )
                    ),
                }
            ).GetTypeName(),
        };
    }

    private string Rewrite(FormattingContext context, Dictionary dictionary)
    {
        var wrappedType = context.Context[dictionary.WrappedTypeReference.Name];

        return wrappedType switch
        {
            Primitive or Array => dictionary.GetTypeName(),
            _ => (
                dictionary with
                {
                    WrappedTypeReference = GeneratedTypeReference.FromResolved(
                        new Primitive(
                            $"{userGeneratedClassName}_{wrappedType.GetTypeName()}",
                            wrappedType.IsNullable
                        )
                    ),
                }
            ).GetTypeName(),
        };
    }
}
