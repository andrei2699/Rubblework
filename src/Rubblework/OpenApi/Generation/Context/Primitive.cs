using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal union Primitive(string) : IGeneratedType, ICodeFormatter
{
    public string GetTypeName()
    {
        return this switch
        {
            string s => s,
        };
    }

    public CodeSnippet Format()
    {
        return CodeSnippet.FromString(GetTypeName());
    }
}
