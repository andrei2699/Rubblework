namespace Rubblework.OpenApi.Generation.Context;

internal union ResponseValue(string, Record);

internal sealed record Response(string StatusCode, ResponseValue Value);
