using Rubblework.OpenApi.Generation.Context;

namespace Rubblework.OpenApi.Generation.Format;

internal sealed class GeneratedTypeLookup(Dictionary<string, GeneratedType> types)
    : IGeneratedTypeLookup
{
    public GeneratedType this[string name] => types[name];

    public IEnumerable<GeneratedType> Types => types.Values;
}
