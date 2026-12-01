using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Constant(string Name, string Value) : RecordField(Name)
{
    public override CodeSnippet Format()
    {
        return CodeSnippet.FromString($"public const string {GetNormalizedName()} = \"{Value}\";");
    }
}
