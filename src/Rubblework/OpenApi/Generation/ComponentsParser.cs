using Microsoft.OpenApi;
using Rubblework.OpenApi.Generation.Context;

namespace Rubblework.OpenApi.Generation;

internal static class ComponentsParser
{
    internal static void Parse(GenerationContext context, OpenApiComponents components)
    {
        ParseSchemas(context, components);

        ParseResponses(context, components);
    }

    private static void ParseSchemas(GenerationContext context, OpenApiComponents components)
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

    private static void ParseResponses(GenerationContext context, OpenApiComponents components)
    {
        if (components.Responses is null)
        {
            return;
        }

        foreach (var keyValuePair in components.Responses)
        {
            var responseName = keyValuePair.Key;
            var content = keyValuePair.Value.Content;
            if (content is null)
            {
                continue;
            }

            foreach (var contentPair in content)
            {
                // TODO: handle other types of content types
                if (contentPair.Value.Schema is not null)
                {
                    context.AddComponent(responseName, contentPair.Value.Schema);
                }
            }
        }
    }
}
