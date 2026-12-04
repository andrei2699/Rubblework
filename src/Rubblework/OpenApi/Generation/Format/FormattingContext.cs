using Rubblework.OpenApi.Generation.Context;

namespace Rubblework.OpenApi.Generation.Format;

internal sealed class FormattingContext(IGeneratedTypeLookup context, List<Method> methods)
{
    public CodeSnippet FormatDeclarations()
    {
        var codeSnippet = CodeSnippet.FromString("");

        return context
            .Types.OfType<ICodeDeclarationFormatter>()
            .Aggregate(codeSnippet, (current, declaration) =>
                current.WithSnippet(declaration.Format(context, null)).WithNewLine()
            );
    }

    public CodeSnippet FormatMethods()
    {
        var codeSnippet = CodeSnippet.FromString("");

        return methods.Aggregate(codeSnippet, (current, method) =>
            current.WithSnippet(method.Format(context, null)).WithNewLine()
        );
    }
}
