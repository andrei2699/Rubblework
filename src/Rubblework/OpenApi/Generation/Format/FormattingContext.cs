using Rubblework.OpenApi.Generation.Context;

namespace Rubblework.OpenApi.Generation.Format;

internal sealed class FormattingContext(
    Dictionary<string, GeneratedType> context,
    List<Method> methods
)
{
    public CodeSnippet FormatDeclarations()
    {
        var codeSnippet = CodeSnippet.FromString("");

        return context
            .Values.OfType<ICodeDeclarationFormatter>()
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
