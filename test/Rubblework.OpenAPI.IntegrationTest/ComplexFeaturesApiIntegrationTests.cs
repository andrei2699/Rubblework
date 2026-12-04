using System.Net;
using System.Text.Json;
using Shouldly;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Rubblework.OpenAPI.IntegrationTest;

public sealed class ComplexFeaturesApiIntegrationTests : IClassFixture<WireMockFixture>
{
    private readonly WireMockFixture _fixture;
    private readonly ComplexFeaturesApiClient _client;

    public ComplexFeaturesApiIntegrationTests(WireMockFixture fixture)
    {
        _fixture = fixture;
        _fixture.Reset();
        _client = new ComplexFeaturesApiClient(_fixture.CreateClient());
    }

    [Fact]
    public async Task SearchProducts_WithMultipleTagsExploded_ShouldSendEachTagAsSeparateQueryParam()
    {
        _fixture
            .Server.Given(
                Request
                    .Create()
                    .WithPath("/search/products")
                    .UsingGet()
                    .WithParam("tags", "dotnet", "openapi", "csharp")
            )
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(
                        new
                        {
                            products = new[] { new { id = "p1", name = "SDK Toolkit" } },
                            totalCount = 1,
                        }
                    )
            );

        var response = await _client.searchProducts(
            ["dotnet", "openapi", "csharp"],
            null,
            null,
            null,
            TestContext.Current.CancellationToken
        );

        var result = (ComplexFeaturesApiClient_ProductSearchResult)response.Value!;
        result.ShouldNotBeNull();
        result.totalCount.ShouldBe(1);
        result.products[0].name.ShouldBe("SDK Toolkit");
    }

    [Fact]
    public async Task SearchProducts_WithCategoriesCommaSeparated_ShouldSendSingleCommaSeparatedParam()
    {
        _fixture
            .Server.Given(
                Request
                    .Create()
                    .WithPath("/search/products")
                    .UsingGet()
                    .WithParam("categories", "electronics,hardware,accessories")
            )
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(
                        new
                        {
                            products = new[] { new { id = "p2", name = "HDMI Cable" } },
                            totalCount = 1,
                        }
                    )
            );

        var response = await _client.searchProducts(
            null,
            ["electronics", "hardware", "accessories"],
            null,
            null,
            TestContext.Current.CancellationToken
        );

        var result = (ComplexFeaturesApiClient_ProductSearchResult)response.Value!;
        result.ShouldNotBeNull();
        result.totalCount.ShouldBe(1);
    }

    [Fact]
    public async Task SearchProducts_WithChannelsPipeDelimited_ShouldSendPipeSeparatedParam()
    {
        _fixture
            .Server.Given(
                Request
                    .Create()
                    .WithPath("/search/products")
                    .UsingGet()
                    .WithParam("channels", "web|mobile|pos")
            )
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(new { products = Array.Empty<object>(), totalCount = 0 })
            );

        var response = await _client.searchProducts(
            null,
            null,
            ["web", "mobile", "pos"],
            null,
            TestContext.Current.CancellationToken
        );

        var result = (ComplexFeaturesApiClient_ProductSearchResult)response.Value!;
        result.ShouldNotBeNull();
        result.totalCount.ShouldBe(0);
    }

    [Fact]
    public async Task SearchProducts_WithBooleanFalse_ShouldSerializeLowercaseFalse()
    {
        _fixture
            .Server.Given(
                Request
                    .Create()
                    .WithPath("/search/products")
                    .UsingGet()
                    .WithParam("includeInactive", "false")
            )
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(new { products = Array.Empty<object>(), totalCount = 0 })
            );

        var response = await _client.searchProducts(
            null,
            null,
            null,
            false,
            TestContext.Current.CancellationToken
        );

        var result = (ComplexFeaturesApiClient_ProductSearchResult)response.Value!;
        result.ShouldNotBeNull();
        result.totalCount.ShouldBe(0);
        result.products.ShouldBeEmpty();
    }

    [Fact]
    public async Task SearchProducts_WithBooleanTrue_ShouldSerializeLowercaseTrue()
    {
        _fixture
            .Server.Given(
                Request
                    .Create()
                    .WithPath("/search/products")
                    .UsingGet()
                    .WithParam("includeInactive", "true")
            )
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(new { products = Array.Empty<object>(), totalCount = 0 })
            );

        var response = await _client.searchProducts(
            null,
            null,
            null,
            true,
            TestContext.Current.CancellationToken
        );

        var result = (ComplexFeaturesApiClient_ProductSearchResult)response.Value!;
        result.ShouldNotBeNull();
        result.totalCount.ShouldBe(0);
        result.products.ShouldBeEmpty();
    }

    [Fact]
    public async Task UpdateOrderStatus_WithStringEnumValue_ShouldSerializeEnumAsString()
    {
        var request = new ComplexFeaturesApiClient_OrderStatusUpdateRequest(
            "ORD-001",
            ComplexFeaturesApiClient_OrderStatusUpdateRequest_status.shipped,
            ComplexFeaturesApiClient_OrderStatusUpdateRequest_priority._2
        );

        _fixture
            .Server.Given(
                Request
                    .Create()
                    .WithPath("/orders/status")
                    .UsingPost()
                    .WithBodyAsJson(
                        new
                        {
                            orderId = "ORD-001",
                            status = "shipped",
                            priority = 2,
                        }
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
                            orderId = "ORD-001",
                            status = "shipped",
                            priority = 2,
                        }
                    )
            );

        var response = await _client.updateOrderStatus(
            request,
            TestContext.Current.CancellationToken
        );

        var result = (ComplexFeaturesApiClient_OrderStatusResponse)response.Value!;
        result.ShouldNotBeNull();
        result.status.ShouldBe(ComplexFeaturesApiClient_OrderStatusResponse_status.shipped);
        result.priority.ShouldBe(ComplexFeaturesApiClient_OrderStatusResponse_priority._2);
    }

    [Fact]
    public async Task UpdateOrderStatus_WithUnrecognizedEnumValue_ShouldRejectResponse()
    {
        var request = new ComplexFeaturesApiClient_OrderStatusUpdateRequest(
            "ORD-002",
            ComplexFeaturesApiClient_OrderStatusUpdateRequest_status.processing,
            ComplexFeaturesApiClient_OrderStatusUpdateRequest_priority._1
        );

        _fixture
            .Server.Given(Request.Create().WithPath("/orders/status").UsingPost())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(
                        new
                        {
                            orderId = "ORD-002",
                            status = "on_hold",
                            priority = 1,
                        }
                    )
            );

        await Should.ThrowAsync<JsonException>(async () =>
        {
            await _client.updateOrderStatus(request, TestContext.Current.CancellationToken);
        });
    }

    [Fact]
    public async Task UpdateTenantMetadata_WithTypedStringDictionary_ShouldSerializeAndDeserializeCorrectly()
    {
        const string tenantId = "tenant-acme-corp";
        var request = new ComplexFeaturesApiClient_TenantMetadataRequest(
            "ACME Corp",
            new Dictionary<string, string>
            {
                { "region", "us-east-1" },
                { "tier", "enterprise" },
                { "contactEmail", "admin@acme.com" },
            },
            null!
        );

        _fixture
            .Server.Given(Request.Create().WithPath($"/tenants/{tenantId}/metadata").UsingPost())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(
                        new
                        {
                            tenantId,
                            attributes = new Dictionary<string, string>
                            {
                                { "region", "us-east-1" },
                                { "tier", "enterprise" },
                                { "contactEmail", "admin@acme.com" },
                            },
                        }
                    )
            );

        var response = await _client.updateTenantMetadata(
            tenantId,
            request,
            TestContext.Current.CancellationToken
        );

        var result = (ComplexFeaturesApiClient_TenantMetadataResponse)response.Value!;
        result.ShouldNotBeNull();
        result.tenantId.ShouldBe(tenantId);
        result.attributes["region"].ShouldBe("us-east-1");
        result.attributes["tier"].ShouldBe("enterprise");
        result.attributes["contactEmail"].ShouldBe("admin@acme.com");
    }

    [Fact]
    public async Task UpdateTenantMetadata_WithEmptyDictionary_ShouldSerializeAsEmptyObject()
    {
        const string tenantId = "tenant-empty-attrs";
        var request = new ComplexFeaturesApiClient_TenantMetadataRequest(
            "Empty Tenant",
            new Dictionary<string, string>(),
            null!
        );

        _fixture
            .Server.Given(Request.Create().WithPath($"/tenants/{tenantId}/metadata").UsingPost())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(new { tenantId, attributes = new { } })
            );

        var response = await _client.updateTenantMetadata(
            tenantId,
            request,
            TestContext.Current.CancellationToken
        );

        var result = (ComplexFeaturesApiClient_TenantMetadataResponse)response.Value!;
        result.ShouldNotBeNull();
        result.attributes.ShouldBeEmpty();

        var requestBody = _fixture.Server.LogEntries.Single().RequestMessage?.Body;
        using var requestJson = JsonDocument.Parse(requestBody!);
        requestJson.RootElement.GetProperty("name").GetString().ShouldBe("Empty Tenant");

        var attributes = requestJson.RootElement.GetProperty("attributes");
        attributes.ValueKind.ShouldBe(JsonValueKind.Object);
        attributes.EnumerateObject().ShouldBeEmpty();
    }

    [Fact]
    public async Task GetCategoryTree_WithShallowTree_ShouldDeserializeRecursiveStructure()
    {
        _fixture
            .Server.Given(Request.Create().WithPath("/catalog/categories/tree").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(
                        new
                        {
                            id = 1,
                            name = "Electronics",
                            subcategories = new[]
                            {
                                new
                                {
                                    id = 2,
                                    name = "Computers",
                                    subcategories = Array.Empty<object>(),
                                },
                                new
                                {
                                    id = 3,
                                    name = "Phones",
                                    subcategories = Array.Empty<object>(),
                                },
                            },
                        }
                    )
            );

        var response = await _client.getCategoryTree(TestContext.Current.CancellationToken);

        var root = (ComplexFeaturesApiClient_CategoryNode)response.Value!;
        root.ShouldNotBeNull();
        root.id.ShouldBe(1);
        root.name.ShouldBe("Electronics");
        root.subcategories.ShouldNotBeNull();
        root.subcategories.Count.ShouldBe(2);
        root.subcategories[0].name.ShouldBe("Computers");
        root.subcategories[1].name.ShouldBe("Phones");
    }

    [Fact]
    public async Task GetCategoryTree_WithDeeplyNestedTree_ShouldDeserializeFourLevels()
    {
        _fixture
            .Server.Given(Request.Create().WithPath("/catalog/categories/tree").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(
                        new
                        {
                            id = 1,
                            name = "Root",
                            subcategories = new[]
                            {
                                new
                                {
                                    id = 2,
                                    name = "Level 2",
                                    subcategories = new[]
                                    {
                                        new
                                        {
                                            id = 3,
                                            name = "Level 3",
                                            subcategories = new[]
                                            {
                                                new
                                                {
                                                    id = 4,
                                                    name = "Level 4 Leaf",
                                                    subcategories = Array.Empty<object>(),
                                                },
                                            },
                                        },
                                    },
                                },
                            },
                        }
                    )
            );

        var response = await _client.getCategoryTree(TestContext.Current.CancellationToken);

        var root = (ComplexFeaturesApiClient_CategoryNode)response.Value!;
        root.ShouldNotBeNull();
        root.name.ShouldBe("Root");

        var level2 = root.subcategories[0];
        level2.name.ShouldBe("Level 2");

        var level3 = level2.subcategories[0];
        level3.name.ShouldBe("Level 3");

        var level4 = level3.subcategories[0];
        level4.name.ShouldBe("Level 4 Leaf");
        level4.subcategories.ShouldBeEmpty();
    }

    [Fact]
    public async Task GetUserProfile_WithAllOfComposition_ShouldDeserializeBaseAndDerivedPropertiesTogether()
    {
        const string userId = "user-42";

        _fixture
            .Server.Given(Request.Create().WithPath($"/users/{userId}").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(
                        new
                        {
                            id = userId,
                            createdAt = "2024-01-15T08:30:00Z",
                            username = "john_doe",
                            email = "john@example.com",
                        }
                    )
            );

        var response = await _client.getUserProfile(userId, TestContext.Current.CancellationToken);

        var profile = (ComplexFeaturesApiClient_UserProfile)response.Value!;
        profile.ShouldNotBeNull();
        profile.id.ShouldBe(userId);
        profile.createdAt.ShouldBe(
            DateTimeOffset.Parse(
                "2024-01-15T08:30:00Z",
                System.Globalization.CultureInfo.InvariantCulture
            )
        );
        profile.username.ShouldBe("john_doe");
        profile.email.ShouldBe("john@example.com");
    }

    // TODO: uncomment when we support multiple content types
    /*
    [Fact]
    public async Task RequestToken_WithFormUrlEncodedBody_ShouldSendFormEncodedRequestAndReturnToken()
    {
        var formRequest = new ComplexFeaturesApiClient_TokenRequestForm(
            "client_credentials",
            "my-client-id",
            "my-secret",
            "read write"
        );

        _fixture
            .Server.Given(
                Request
                    .Create()
                    .WithPath("/oauth/token")
                    .UsingPost()
                    .WithHeader("Content-Type", "application/x-www-form-urlencoded")
                    .WithBody(
                        "grant_type=client_credentials&client_id=my-client-id&client_secret=my-secret&scope=read+write"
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
                            access_token = "eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9",
                            token_type = "Bearer",
                            expires_in = 3600,
                        }
                    )
            );

        var response = await _client.requestToken(
            formRequest,
            TestContext.Current.CancellationToken
        );

        var token = (ComplexFeaturesApiClient_TokenResponse)response.Value!;
        token.ShouldNotBeNull();
        token.access_token.ShouldBe("eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9");
        token.token_type.ShouldBe("Bearer");
        token.expires_in.ShouldBe(3600);
    }
    */

    /*
    [Fact]
    public async Task RequestToken_WithoutOptionalScope_ShouldOmitScopeFromFormBody()
    {
        var formRequest = new ComplexFeaturesApiClient_TokenRequestForm(
            "client_credentials",
            "my-client-id",
            "my-secret",
            null!
        );

        _fixture
            .Server.Given(
                Request
                    .Create()
                    .WithPath("/oauth/token")
                    .UsingPost()
                    .WithHeader("Content-Type", "application/x-www-form-urlencoded")
                    .WithBody(
                        "grant_type=client_credentials&client_id=my-client-id&client_secret=my-secret"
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
                            access_token = "minimal-token-no-scope",
                            token_type = "Bearer",
                            expires_in = 1800,
                        }
                    )
            );

        var response = await _client.requestToken(
            formRequest,
            TestContext.Current.CancellationToken
        );

        var token = (ComplexFeaturesApiClient_TokenResponse)response.Value!;
        token.ShouldNotBeNull();
        token.access_token.ShouldBe("minimal-token-no-scope");
    }
    */

    /*
    [Fact]
    public async Task DownloadReport_WhenBinaryContentReturned_ShouldDeserializeAsByteArray()
    {
        const string reportId = "report-q4-2026";
        var pdfContent = "%PDF"u8.ToArray();

        _fixture
            .Server.Given(Request.Create().WithPath($"/reports/{reportId}/download").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/octet-stream")
                    .WithBody(pdfContent)
            );

        var response = await _client.downloadReport(
            reportId,
            TestContext.Current.CancellationToken
        );

        var bytes = (byte[])response.Value!;
        bytes.ShouldNotBeNull();
        bytes.Length.ShouldBeGreaterThan(0);
        bytes[0].ShouldBe((byte)0x25);
        bytes[1].ShouldBe((byte)0x50);
    }
    */

    /*
    [Fact]
    public async Task DownloadReport_WhenEmptyBinaryReturned_ShouldDeserializeAsEmptyByteArray()
    {
        const string reportId = "report-empty";

        _fixture
            .Server.Given(Request.Create().WithPath($"/reports/{reportId}/download").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/octet-stream")
                    .WithBody(Array.Empty<byte>())
            );

        var response = await _client.downloadReport(
            reportId,
            TestContext.Current.CancellationToken
        );

        var bytes = (byte[])response.Value!;
        bytes.ShouldNotBeNull();
        bytes.ShouldBeEmpty();
    }
    */
}
