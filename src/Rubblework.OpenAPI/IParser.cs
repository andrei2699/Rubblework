using Rubblework.OpenAPI.V3._2;

namespace Rubblework.OpenAPI;

// TODO: support yaml as well
public interface IParser
{
    Task<OpenApiDescription> ParseAsync(
        Stream stream,
        CancellationToken cancellationToken = default
    );
}
