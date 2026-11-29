using Microsoft.OpenApi;
using Rubblework.OpenApi.Generation.Context;

namespace Rubblework.OpenApi.Generation;

internal static class ComponentsParser
{
    internal static void Parse(GenerationContext context, OpenApiComponents components)
    {
        if (components.Schemas is not null)
        {
            foreach (var keyValuePair in components.Schemas)
            {
                context.AddComponent(keyValuePair.Key, keyValuePair.Value);
            }
        }

        if (components.Responses is not null)
        {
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
}
