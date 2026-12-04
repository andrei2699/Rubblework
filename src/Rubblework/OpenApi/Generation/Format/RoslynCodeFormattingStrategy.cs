using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Rubblework.OpenApi.Generation.Format;

internal sealed class RoslynCodeFormattingStrategy : ICodeFormattingStrategy
{
    public string Format(string source)
    {
        var syntaxRoot = CSharpSyntaxTree.ParseText(source).GetRoot();
        return syntaxRoot.NormalizeWhitespace(indentation: "    ", eol: "\n").ToFullString();
    }
}
