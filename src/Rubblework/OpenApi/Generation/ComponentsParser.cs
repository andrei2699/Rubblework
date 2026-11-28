using Microsoft.OpenApi;
using Rubblework.OpenApi.Generation.Context;

namespace Rubblework.OpenApi.Generation;

internal static class ComponentsParser
{
    internal static void Parse(GenerationContext context, OpenApiComponents components)
    {
        if (components.Schemas is null)
        {
            return;
        }

        foreach (var keyValuePair in components.Schemas)
        {
            context.AddComponent(keyValuePair.Key, keyValuePair.Value);
        }
    }
}
