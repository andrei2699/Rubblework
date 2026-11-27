using WireMock.Server;

namespace Rubblework.OpenAPI.IntegrationTest;

public sealed class WireMockFixture : IAsyncLifetime
{
    public WireMockServer Server { get; private set; } = null!;

    private string BaseUrl => Server.Url!;

    public HttpClient CreateClient()
    {
        return new HttpClient { BaseAddress = new Uri(BaseUrl) };
    }

    public void Reset()
    {
        Server.Reset();
    }

    public ValueTask InitializeAsync()
    {
        Server = WireMockServer.Start();
        return ValueTask.CompletedTask;
    }

    public ValueTask DisposeAsync()
    {
        Server.Stop();
        Server.Dispose();
        return ValueTask.CompletedTask;
    }
}
