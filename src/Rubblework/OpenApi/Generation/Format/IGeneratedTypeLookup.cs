using Rubblework.OpenApi.Generation.Context;

namespace Rubblework.OpenApi.Generation.Format;

internal interface IGeneratedTypeLookup
{
    GeneratedType this[string name] { get; }

    IEnumerable<GeneratedType> Types { get; }
}
