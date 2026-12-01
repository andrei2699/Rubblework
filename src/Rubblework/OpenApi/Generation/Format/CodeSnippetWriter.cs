using Rubblework.OpenApi.Generation.Context;
using Array = Rubblework.OpenApi.Generation.Context.Array;

namespace Rubblework.OpenApi.Generation.Format;

internal sealed class CodeSnippetWriter(string userGeneratedClassName) : ICodeSnippetRewriter
{
    public string Rewrite(GeneratedType generatedType)
    {
        return generatedType switch
        {
            Record or Union => $"{userGeneratedClassName}_{generatedType.GetTypeName()}",
            VoidType or Primitive => generatedType.GetTypeName(),
            Array { WrappedType: Primitive } array => array.GetTypeName(),
            Array { WrappedType: Array } array => array.GetTypeName(),
            Array array => (
                array with
                {
                    WrappedType = new Primitive(
                        $"{userGeneratedClassName}_{array.WrappedType.GetTypeName()}",
                        array.WrappedType.IsNullable
                    ),
                }
            ).GetTypeName(),
            Dictionary { WrappedType: Primitive } dictionary => dictionary.GetTypeName(),
            Dictionary { WrappedType: Array } dictionary => dictionary.GetTypeName(),
            Dictionary dictionary => (
                dictionary with
                {
                    WrappedType = new Primitive(
                        $"{userGeneratedClassName}_{dictionary.WrappedType.GetTypeName()}",
                        dictionary.WrappedType.IsNullable
                    ),
                }
            ).GetTypeName(),
        };
    }
}
