using System.Text.Json;
using Rubblework.OpenAPI.V3._2;

namespace Rubblework.OpenAPI;

public sealed class JsonParser : IParser
{
    public async Task<OpenApiDescription> ParseAsync(
        Stream stream,
        CancellationToken cancellationToken = default
    )
    {
        var description = await JsonSerializer.DeserializeAsync<OpenApiDescription>(
            stream,
            cancellationToken: cancellationToken
        );

        // TODO: add all the other validations
        // TODO: handle invalid JSON
        return description!;
    }
}
