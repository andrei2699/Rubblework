using System.Net;
using Shouldly;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Rubblework.OpenAPI.IntegrationTest;

public sealed class AdvancedApiIntegrationTests : IClassFixture<WireMockFixture>
{
    private readonly WireMockFixture _fixture;
    private readonly AdvancedApiClient _client;

    public AdvancedApiIntegrationTests(WireMockFixture fixture)
    {
        _fixture = fixture;
        _fixture.Reset();
        _client = new AdvancedApiClient(_fixture.CreateClient());
    }

    [Fact]
    public async Task UpdateItem_WhenPutWithUuidAndDateTime_ShouldSendSerializedBodyAndReturn200()
    {
        var itemId = Guid.Parse("e3f8480d-85e8-463f-91a5-3a0cb8b350f6");
        var updatedAt = new DateTimeOffset(2026, 11, 29, 12, 0, 0, TimeSpan.Zero);
        var payload = new AdvancedApiClient_UpdateItemPayload(
            "Industrial Drill",
            450.00,
            updatedAt
        );

        _fixture
            .Server.Given(
                Request
                    .Create()
                    .WithPath($"/items/{itemId}")
                    .UsingPut()
                    .WithBodyAsJson(
                        """
                        {
                          "name" : "Industrial Drill",
                          "price" : 450,
                          "updatedAt" : "2026-11-29T12:00:00+00:00"
                        }
                        """
                    )
            )
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(
                        new
                        {
                            id = itemId,
                            name = "Industrial Drill",
                            price = 450.00,
                            version = 2,
                        }
                    )
            );

        var response = await _client.updateItem(
            itemId,
            payload,
            null,
            TestContext.Current.CancellationToken
        );

        var item = (AdvancedApiClient_ItemResponse)response.Value!;
        item.ShouldNotBeNull();
        item.id.ShouldBe(itemId);
        item.name.ShouldBe("Industrial Drill");
        item.price.ShouldBe(450.00);
        item.version.ShouldBe(2);
    }

    [Fact]
    public async Task UpdateItem_WithIfMatchHeader_ShouldIncludeHeaderInRequest()
    {
        var itemId = Guid.Parse("a1b2c3d4-e5f6-7a8b-9c0d-1e2f3a4b5c6d");
        const string etag = "\"v1-hash-abc\"";
        var payload = new AdvancedApiClient_UpdateItemPayload(
            "Calibrated Sensor",
            99.00,
            DateTimeOffset.UtcNow
        );

        _fixture
            .Server.Given(
                Request
                    .Create()
                    .WithPath($"/items/{itemId}")
                    .UsingPut()
                    .WithHeader("If-Match", etag)
            )
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(
                        new
                        {
                            id = itemId,
                            name = "Calibrated Sensor",
                            price = 99.00,
                            version = 2,
                        }
                    )
            );

        var response = await _client.updateItem(
            itemId,
            payload,
            etag,
            TestContext.Current.CancellationToken
        );

        var item = (AdvancedApiClient_ItemResponse)response.Value!;
        item.ShouldNotBeNull();
        item.id.ShouldBe(itemId);
    }

    [Fact]
    public async Task PatchItem_WhenPartialUpdate_ShouldSendPatchVerbAndReturnUpdatedItem()
    {
        var itemId = Guid.Parse("f47ac10b-58cc-4372-a567-0e02b2c3d479");
        var patchPayload = new AdvancedApiClient_PatchItemPayload(null!, 299.99);

        _fixture
            .Server.Given(
                Request
                    .Create()
                    .WithPath($"/items/{itemId}")
                    .UsingPatch()
                    .WithBodyAsJson(
                        """
                        { 
                            "name": null, 
                            "price":  299.99
                        }
                        """
                    )
            )
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(
                        new
                        {
                            id = itemId,
                            name = "Existing Item",
                            price = 299.99,
                            version = 3,
                        }
                    )
            );

        var response = await _client.patchItem(
            itemId,
            patchPayload,
            TestContext.Current.CancellationToken
        );

        var item = (AdvancedApiClient_ItemResponse)response.Value!;
        item.ShouldNotBeNull();
        item.price.ShouldBe(299.99);
        item.version.ShouldBe(3);
    }

    [Fact]
    public async Task DeleteItem_WhenDeleteVerbSuccessful_ShouldReturnNullFor204NoContent()
    {
        var itemId = Guid.Parse("bb9a8449-3e0e-4363-9d41-45a8b7537b03");

        _fixture
            .Server.Given(Request.Create().WithPath($"/items/{itemId}").UsingDelete())
            .RespondWith(Response.Create().WithStatusCode(HttpStatusCode.NoContent));

        var response = await _client.deleteItem(
            itemId,
            null,
            TestContext.Current.CancellationToken
        );

        response.ShouldBeNull();
    }

    [Fact]
    public async Task DeleteItem_WithCorrelationIdHeader_ShouldIncludeCustomHeaderInDeleteRequest()
    {
        var itemId = Guid.Parse("11223344-5566-7788-99aa-bbccddeeff00");
        const string correlationId = "corr-req-trace-xyz-987";

        _fixture
            .Server.Given(
                Request
                    .Create()
                    .WithPath($"/items/{itemId}")
                    .UsingDelete()
                    .WithHeader("X-Correlation-ID", correlationId)
            )
            .RespondWith(Response.Create().WithStatusCode(HttpStatusCode.NoContent));

        var response = await _client.deleteItem(
            itemId,
            correlationId,
            TestContext.Current.CancellationToken
        );

        response.ShouldBeNull();
    }

    [Fact]
    public async Task CheckItemExists_WhenHeadRequest_ShouldSendHeadVerbAndSucceedWithoutResponseBody()
    {
        var itemId = Guid.Parse("01a22be4-ee06-732d-9d44-6661805a0c2b");

        _fixture
            .Server.Given(Request.Create().WithPath($"/items/{itemId}").UsingHead())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("X-Item-Status", "Active")
            );

        await Should.NotThrowAsync(async () =>
        {
            await _client.checkItemExists(itemId, TestContext.Current.CancellationToken);
        });
    }

    [Fact]
    public async Task CheckItemExists_WhenItemMissing_ShouldThrowOrHandleNotFound()
    {
        var itemId = Guid.Parse("00000000-0000-0000-0000-000000000000");

        _fixture
            .Server.Given(Request.Create().WithPath($"/items/{itemId}").UsingHead())
            .RespondWith(Response.Create().WithStatusCode(HttpStatusCode.NotFound));

        await Should.NotThrowAsync(async () =>
        {
            await _client.checkItemExists(itemId, TestContext.Current.CancellationToken);
        });
    }

    [Fact]
    public async Task GetSystemStatus_WhenSuccess200_ShouldReturnSystemStatusModel()
    {
        _fixture
            .Server.Given(Request.Create().WithPath("/health/status").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(new { status = "Healthy", uptimeSeconds = 864000L })
            );

        var response = await _client.getSystemStatus(TestContext.Current.CancellationToken);

        var status = (AdvancedApiClient_SystemStatus)response.Value!;
        status.ShouldNotBeNull();
        status.status.ShouldBe("Healthy");
        status.uptimeSeconds.ShouldBe(864000L);
    }

    [Fact]
    public async Task GetSystemStatus_When4xxWildcardStatusCodeReturned_ShouldDeserializeToClientError()
    {
        _fixture
            .Server.Given(Request.Create().WithPath("/health/status").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.TooManyRequests)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(new { statusCode = 429, clientMessage = "Rate limit exceeded" })
            );

        var response = await _client.getSystemStatus(TestContext.Current.CancellationToken);

        var clientError = (AdvancedApiClient_ClientError)response.Value!;
        clientError.ShouldNotBeNull();
        clientError.statusCode.ShouldBe(429);
        clientError.clientMessage.ShouldBe("Rate limit exceeded");
    }

    [Fact]
    public async Task GetSystemStatus_When5xxWildcardStatusCodeReturned_ShouldDeserializeToServerError()
    {
        _fixture
            .Server.Given(Request.Create().WithPath("/health/status").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.BadGateway)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(
                        new { statusCode = 502, serverMessage = "Upstream cluster failure" }
                    )
            );

        var response = await _client.getSystemStatus(TestContext.Current.CancellationToken);

        var serverError = (AdvancedApiClient_ServerError)response.Value!;
        serverError.ShouldNotBeNull();
        serverError.statusCode.ShouldBe(502);
        serverError.serverMessage.ShouldBe("Upstream cluster failure");
    }
}
