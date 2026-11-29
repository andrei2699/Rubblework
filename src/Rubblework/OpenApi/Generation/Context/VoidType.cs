using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal union VoidType(string) : IGeneratedType, ICodeFormatter
{
    public string GetTypeName() => "void";

    public CodeSnippet Format()
    {
        return CodeSnippet.FromString(GetTypeName());
    }
}
