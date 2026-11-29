namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Union(string Name, List<GeneratedType> Types) : IGenerationElement
{
    public string Format()
    {
        var typesString = string.Join(", ", Types.Select(p => p.GetTypeName()));

        return $"public union {Name}({typesString});";
    }
}
