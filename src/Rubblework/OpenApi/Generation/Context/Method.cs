namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Method(
    string Name,
    HttpMethod Verb,
    string Url,
    List<Parameter> Parameters,
    List<Response> Response
) : IGenerationElement
{
    public string Format()
    {
        var responseType = "int";
        var parametersString = string.Join(
            ", ",
            Parameters.Select(p => p.Format()).Concat(["CancellationToken token = default"])
        );

        // TODO: handle the void case
        // TODO: handle parameters
        // TODO: handle all the status code, including patterns
        // TODO: extract the common json extraction in common method

        return $$"""
            public async Task<{{responseType}}> {{Name}}({{parametersString}})
            {
               var response = await _client.{{GetClientMethod()}}("{{Url}}", cancellationToken: token);
                  
               if (response.StatusCode == HttpStatusCode.OK)
               {
                   var responseStream = await response.Content.ReadAsStreamAsync();

                   return await JsonSerializer.DeserializeAsync<int>(responseStream, cancellationToken: token);
               }
               throw new ArgumentException("Unexpected response", "{{Verb}}");
            }
            """;
    }

    private string GetClientMethod()
    {
        if (Verb == HttpMethod.Get)
        {
            return "GetAsync";
        }

        if (Verb == HttpMethod.Post)
        {
            return "PostAsync";
        }

        throw new ArgumentOutOfRangeException(nameof(Verb));
    }
}
