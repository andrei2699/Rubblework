using Rubblework.OpenApi.Generation.Context;

namespace Rubblework.OpenApi.Generation.Format;

internal sealed class FormattingContext(
    Dictionary<string, GeneratedType> context,
    List<Method> methods
)
{
    public Dictionary<string, GeneratedType> Context => context;

    public CodeSnippet FormatRecords()
    {
        var codeSnippet = CodeSnippet.FromString("");

        return context.Values.Aggregate(codeSnippet, (current, resolvedType) =>
            resolvedType switch
            {
                Record record => current.WithSnippet(record.Format(context, null)).WithNewLine(),
                Union union => current.WithSnippet(union.Format(context, null)).WithNewLine(),
                _ => current,
            }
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
