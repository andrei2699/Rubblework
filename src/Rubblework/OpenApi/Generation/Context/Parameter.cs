namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Parameter(string Name, string Type) : IGenerationElement
{
    public string Format()
    {
        // TODO: handle c# keywords
        return $"{Type} @{Name}";
    }
}
