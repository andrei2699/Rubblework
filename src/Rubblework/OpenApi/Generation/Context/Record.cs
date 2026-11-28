namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Record(string Name, List<Parameter> Parameters) : IGenerationElement
{
    public string Format()
    {
        var parametersString = string.Join(", ", Parameters.Select(p => p.Format()));

        return $"public sealed record {Name}({parametersString});";
    }
}
