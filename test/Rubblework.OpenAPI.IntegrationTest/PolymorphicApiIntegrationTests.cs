using System.Net;
using System.Text.Json;
using Shouldly;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Rubblework.OpenAPI.IntegrationTest;

public sealed class PolymorphicApiIntegrationTests : IClassFixture<WireMockFixture>
{
    private readonly WireMockFixture _fixture;
    private readonly PolymorphicApiClient _client;

    public PolymorphicApiIntegrationTests(WireMockFixture fixture)
    {
        _fixture = fixture;
        _fixture.Reset();
        _client = new PolymorphicApiClient(_fixture.CreateClient());
    }

    [Fact]
    public async Task GetTransactionsBatch_WhenArrayContainsMixedConcreteSubtypes_ShouldDeserializeEachToCorrectType()
    {
        _fixture
            .Server.Given(Request.Create().WithPath("/transactions").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(
                        new object[]
                        {
                            new
                            {
                                transactionKind = "sale",
                                id = "batch-tx-001",
                                amount = 120.00,
                                invoiceNumber = "INV-BATCH-1",
                            },
                            new
                            {
                                transactionKind = "refund",
                                id = "batch-tx-002",
                                amount = 30.00,
                                originalSaleId = "batch-tx-001",
                                reason = "Overcharge correction",
                            },
                            new
                            {
                                transactionKind = "auth",
                                id = "batch-tx-003",
                                amount = 500.00,
                                expiresAt = "2026-12-31T00:00:00Z",
                            },
                        }
                    )
            );

        var response = await _client.getTransactionsBatch(TestContext.Current.CancellationToken);

        var batch = (List<PolymorphicApiClient_TransactionResult>)response.Value!;
        batch.ShouldNotBeNull();
        batch.Count.ShouldBe(3);

        var sale = batch[0] as PolymorphicApiClient_SaleTransaction;
        sale.ShouldNotBeNull();
        sale.invoiceNumber.ShouldBe("INV-BATCH-1");

        var refund = batch[1] as PolymorphicApiClient_RefundTransaction;
        refund.ShouldNotBeNull();
        refund.reason.ShouldBe("Overcharge correction");

        var auth = batch[2] as PolymorphicApiClient_AuthorizationTransaction;
        auth.ShouldNotBeNull();
        auth.expiresAt.ShouldBe("2026-12-31T00:00:00Z");
    }

    [Fact]
    public async Task GetTransaction_WhenSaleTransactionReturned_ShouldDeserializeToSaleTransaction()
    {
        const string transactionId = "tx-sale-001";
        _fixture
            .Server.Given(Request.Create().WithPath($"/transactions/{transactionId}").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(
                        new
                        {
                            transactionKind = "sale",
                            id = transactionId,
                            amount = 149.99,
                            invoiceNumber = "INV-2026-0001",
                        }
                    )
            );

        var response = await _client.getTransaction(
            transactionId,
            TestContext.Current.CancellationToken
        );

        var sale = (PolymorphicApiClient_SaleTransaction)response.Value!;
        sale.ShouldNotBeNull();
        sale.id.ShouldBe(transactionId);
        sale.amount.ShouldBe(149.99);
        sale.invoiceNumber.ShouldBe("INV-2026-0001");
    }

    [Fact]
    public async Task GetTransaction_WhenNestedPolymorphicPropertyPresent_ShouldDeserializeNestedDiscriminator()
    {
        const string transactionId = "tx-sale-nested-card";
        _fixture
            .Server.Given(Request.Create().WithPath($"/transactions/{transactionId}").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(
                        new
                        {
                            transactionKind = "sale",
                            id = transactionId,
                            amount = 250.00,
                            invoiceNumber = "INV-NESTED-99",
                            payment = new { paymentType = "card", lastFourDigits = "4242" },
                        }
                    )
            );

        var response = await _client.getTransaction(
            transactionId,
            TestContext.Current.CancellationToken
        );

        var sale = (PolymorphicApiClient_SaleTransaction)response.Value!;
        sale.ShouldNotBeNull();
        var card = sale.payment as PolymorphicApiClient_CreditCardPayment;
        card.ShouldNotBeNull();
        card.lastFourDigits.ShouldBe("4242");
    }

    [Fact]
    public async Task GetTransaction_WhenRefundTransactionReturned_ShouldDeserializeToRefundTransaction()
    {
        const string transactionId = "tx-refund-002";
        _fixture
            .Server.Given(Request.Create().WithPath($"/transactions/{transactionId}").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(
                        new
                        {
                            transactionKind = "refund",
                            id = transactionId,
                            amount = 49.50,
                            originalSaleId = "tx-sale-001",
                            reason = "Damaged during shipment",
                        }
                    )
            );

        var response = await _client.getTransaction(
            transactionId,
            TestContext.Current.CancellationToken
        );

        var refund = (PolymorphicApiClient_RefundTransaction)response.Value!;
        refund.ShouldNotBeNull();
        refund.id.ShouldBe(transactionId);
        refund.amount.ShouldBe(49.50);
        refund.originalSaleId.ShouldBe("tx-sale-001");
        refund.reason.ShouldBe("Damaged during shipment");
    }

    [Fact]
    public async Task GetTransaction_WhenAuthorizationTransactionReturned_ShouldDeserializeToAuthorizationTransaction()
    {
        const string transactionId = "tx-auth-003";
        _fixture
            .Server.Given(Request.Create().WithPath($"/transactions/{transactionId}").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(
                        new
                        {
                            transactionKind = "auth",
                            id = transactionId,
                            amount = 300.00,
                            expiresAt = "2026-12-31T23:59:59Z",
                        }
                    )
            );

        var response = await _client.getTransaction(
            transactionId,
            TestContext.Current.CancellationToken
        );

        var auth = (PolymorphicApiClient_AuthorizationTransaction)response.Value!;
        auth.ShouldNotBeNull();
        auth.id.ShouldBe(transactionId);
        auth.amount.ShouldBe(300.00);
        auth.expiresAt.ShouldBe("2026-12-31T23:59:59Z");
    }

    [Fact]
    public async Task GetTransaction_WhenPayloadContainsExtraUnknownProperties_ShouldDeserializeKnownFields()
    {
        const string transactionId = "tx-extra-fields-004";
        _fixture
            .Server.Given(Request.Create().WithPath($"/transactions/{transactionId}").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(
                        new
                        {
                            transactionKind = "sale",
                            id = transactionId,
                            amount = 89.00,
                            invoiceNumber = "INV-EXTRA-01",
                            unexpectedMetadata = "some-internal-data",
                            schemaVersionV2 = true,
                        }
                    )
            );

        var response = await _client.getTransaction(
            transactionId,
            TestContext.Current.CancellationToken
        );

        var sale = (PolymorphicApiClient_SaleTransaction)response.Value!;
        sale.ShouldNotBeNull();
        sale.id.ShouldBe(transactionId);
        sale.invoiceNumber.ShouldBe("INV-EXTRA-01");
    }

    [Fact]
    public async Task GetTransaction_WhenDiscriminatorValueHasDifferentCasing_ShouldRejectResponse()
    {
        const string transactionId = "tx-uppercase-discriminator";
        _fixture
            .Server.Given(Request.Create().WithPath($"/transactions/{transactionId}").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(
                        new
                        {
                            transactionKind = "SALE",
                            id = transactionId,
                            amount = 75.00,
                            invoiceNumber = "INV-UPPER-01",
                        }
                    )
            );

        await Should.ThrowAsync<JsonException>(async () =>
        {
            await _client.getTransaction(transactionId, TestContext.Current.CancellationToken);
        });
    }

    [Fact]
    public async Task GetTransaction_WhenUnrecognizedDiscriminatorKind_ShouldRejectResponse()
    {
        const string transactionId = "tx-crypto-999";
        _fixture
            .Server.Given(Request.Create().WithPath($"/transactions/{transactionId}").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(
                        new
                        {
                            transactionKind = "crypto_transfer",
                            id = transactionId,
                            amount = 0.5,
                        }
                    )
            );

        await Should.ThrowAsync<JsonException>(async () =>
        {
            await _client.getTransaction(transactionId, TestContext.Current.CancellationToken);
        });
    }

    [Fact]
    public async Task GetTransaction_WhenDefaultErrorReturned_ShouldDeserializeToErrorWithinUnion()
    {
        const string transactionId = "tx-error-500";
        _fixture
            .Server.Given(Request.Create().WithPath($"/transactions/{transactionId}").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.InternalServerError)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(new { code = 500, message = "Payment gateway unavailable" })
            );

        var response = await _client.getTransaction(
            transactionId,
            TestContext.Current.CancellationToken
        );

        var error = (PolymorphicApiClient_Error)response.Value!;
        error.ShouldNotBeNull();
        error.code.ShouldBe(500);
        error.message.ShouldBe("Payment gateway unavailable");
    }

    [Fact]
    public async Task Authenticate_WithUsernamePasswordCredentials_ShouldSendPayloadAndReturnToken()
    {
        var credentials = new PolymorphicApiClient_UsernamePasswordAuth("john_doe", "P@ssw0rd123!");
        _fixture
            .Server.Given(
                Request
                    .Create()
                    .WithPath("/auth/login")
                    .UsingPost()
                    .WithBodyAsJson(new { username = "john_doe", password = "P@ssw0rd123!" })
            )
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(new { token = "jwt.session.token.xyz" })
            );

        var response = await _client.authenticate(
            credentials,
            TestContext.Current.CancellationToken
        );

        var success = (PolymorphicApiClient_AuthSuccess)response.Value!;
        success.ShouldNotBeNull();
        success.token.ShouldBe("jwt.session.token.xyz");
    }

    [Fact]
    public async Task Authenticate_WithApiKeyCredentials_ShouldSendPayloadAndReturnToken()
    {
        var credentials = new PolymorphicApiClient_ApiKeyAuth(
            "api-key-secret-999",
            "X-Custom-Auth"
        );
        _fixture
            .Server.Given(
                Request
                    .Create()
                    .WithPath("/auth/login")
                    .UsingPost()
                    .WithBodyAsJson(
                        new { apiKey = "api-key-secret-999", headerName = "X-Custom-Auth" }
                    )
            )
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(new { token = "jwt.apikey.token.abc" })
            );

        var response = await _client.authenticate(
            credentials,
            TestContext.Current.CancellationToken
        );

        var success = (PolymorphicApiClient_AuthSuccess)response.Value!;
        success.ShouldNotBeNull();
        success.token.ShouldBe("jwt.apikey.token.abc");
    }

    [Fact]
    public async Task Authenticate_WhenUnauthorized_ShouldReturnErrorWithinUnion()
    {
        var invalidCredentials = new PolymorphicApiClient_UsernamePasswordAuth(
            "wrong_user",
            "bad_password"
        );
        _fixture
            .Server.Given(Request.Create().WithPath("/auth/login").UsingPost())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.Unauthorized)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(new { code = 401, message = "Invalid username or password" })
            );

        var response = await _client.authenticate(
            invalidCredentials,
            TestContext.Current.CancellationToken
        );

        var error = (PolymorphicApiClient_Error)response.Value!;
        error.ShouldNotBeNull();
        error.code.ShouldBe(401);
        error.message.ShouldBe("Invalid username or password");
    }

    [Fact]
    public async Task CheckoutOrder_WhenSuccessful200_ShouldReturnReceipt()
    {
        const string orderId = "ORD-2026-42";
        _fixture
            .Server.Given(Request.Create().WithPath($"/orders/{orderId}/checkout").UsingPost())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(new { orderId, total = 99.95 })
            );

        var response = await _client.checkoutOrder(orderId, TestContext.Current.CancellationToken);

        response.ShouldNotBeNull();
        response.Value.ShouldBeOfType<PolymorphicApiClient_checkoutOrder_Union_Response>();
        var receipt = response.Value is PolymorphicApiClient_OrderReceipt orderReceipt
            ? orderReceipt
            : throw new InvalidOperationException("Expected an order receipt response.");
        receipt.ShouldNotBeNull();
        receipt.orderId.ShouldBe(orderId);
        receipt.total.ShouldBe(99.95);
    }

    [Fact]
    public async Task CheckoutOrder_WhenNoContent204_ShouldReturnNullForVoidResponse()
    {
        const string orderId = "ORD-ALREADY-PAID";
        _fixture
            .Server.Given(Request.Create().WithPath($"/orders/{orderId}/checkout").UsingPost())
            .RespondWith(Response.Create().WithStatusCode(HttpStatusCode.NoContent));

        var response = await _client.checkoutOrder(orderId, TestContext.Current.CancellationToken);

        response.ShouldBeNull();
    }

    [Fact]
    public async Task CheckoutOrder_WhenValidationError400_ShouldReturnValidationErrorModel()
    {
        const string orderId = "ORD-INVALID-ITEMS";
        _fixture
            .Server.Given(Request.Create().WithPath($"/orders/{orderId}/checkout").UsingPost())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.BadRequest)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(
                        new { field = "paymentMethod", issue = "Payment method expired" }
                    )
            );

        var response = await _client.checkoutOrder(orderId, TestContext.Current.CancellationToken);

        response.ShouldNotBeNull();
        response.Value.ShouldBeOfType<PolymorphicApiClient_checkoutOrder_Union_Response>();
        var validationError = response.Value
            is PolymorphicApiClient_ValidationError orderValidationError
            ? orderValidationError
            : throw new InvalidOperationException("Expected a validation error response.");
        validationError.ShouldNotBeNull();
        validationError.field.ShouldBe("paymentMethod");
        validationError.issue.ShouldBe("Payment method expired");
    }

    [Fact]
    public async Task CheckoutOrder_WhenInternalServerError500_ShouldReturnGeneralErrorModel()
    {
        const string orderId = "ORD-CRASH-TEST";
        _fixture
            .Server.Given(Request.Create().WithPath($"/orders/{orderId}/checkout").UsingPost())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.InternalServerError)
                    .WithHeader("Content-Type", "application/json")
                    .WithBodyAsJson(new { code = 500, message = "Payment processing node crashed" })
            );

        var response = await _client.checkoutOrder(orderId, TestContext.Current.CancellationToken);

        response.ShouldNotBeNull();
        response.Value.ShouldBeOfType<PolymorphicApiClient_checkoutOrder_Union_Response>();
        var error = response.Value is PolymorphicApiClient_Error orderError
            ? orderError
            : throw new InvalidOperationException("Expected an error response.");
        error.ShouldNotBeNull();
        error.code.ShouldBe(500);
        error.message.ShouldBe("Payment processing node crashed");
    }
}
