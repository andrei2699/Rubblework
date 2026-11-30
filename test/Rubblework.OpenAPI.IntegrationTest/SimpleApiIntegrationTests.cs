using System.Net;
using System.Web;
using Shouldly;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Rubblework.OpenAPI.IntegrationTest;

public sealed class SimpleApiIntegrationTests : IClassFixture<WireMockFixture>
{
    private readonly WireMockFixture _fixture;
    private readonly SimpleApiClient _client;

    public SimpleApiIntegrationTests(WireMockFixture fixture)
    {
        _fixture = fixture;
        _fixture.Reset();
        _client = new SimpleApiClient(_fixture.CreateClient());
    }

    [Fact]
    public async Task ListPets_WhenSuccessful_ShouldReturn200WithPets()
    {
        _fixture
            .Server.Given(Request.Create().WithPath("/pets").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithHeader("x-next", "http://petstore.swagger.io/v1/pets?limit=2&page=2")
                    .WithBody(
                        """
                        [
                          { "id": 1, "name": "Dog", "tag": "canine" },
                          { "id": 2, "name": "Cat", "tag": "feline" }
                        ]
                        """
                    )
            );

        var response = await _client.listPets(null, TestContext.Current.CancellationToken);
        var pets = (List<SimpleApiClient_Pet>)response.Value!;

        pets.ShouldNotBeNull();
        pets.Count.ShouldBe(2);
        pets[0].id.ShouldBe(1);
        pets[0].name.ShouldBe("Dog");
        pets[0].tag.ShouldBe("canine");
        pets[1].id.ShouldBe(2);
        pets[1].name.ShouldBe("Cat");
        pets[1].tag.ShouldBe("feline");
    }

    [Fact]
    public async Task ListPets_WhenEmptyArrayReturned_ShouldReturnEmptyList()
    {
        _fixture
            .Server.Given(Request.Create().WithPath("/pets").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBody("[]")
            );

        var response = await _client.listPets(null, TestContext.Current.CancellationToken);
        var pets = (List<SimpleApiClient_Pet>)response.Value!;

        pets.ShouldNotBeNull();
        pets.ShouldBeEmpty();
    }

    [Fact]
    public async Task ListPets_WithLimitBoundaryMax100_ShouldPassQueryParameter()
    {
        _fixture
            .Server.Given(Request.Create().WithPath("/pets").UsingGet().WithParam("limit", "100"))
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBody("[]")
            );

        var response = await _client.listPets(100, TestContext.Current.CancellationToken);
        var pets = (List<SimpleApiClient_Pet>)response.Value!;

        pets.ShouldNotBeNull();
    }

    [Fact]
    public async Task ListPets_WhenLimitOmitted_ShouldNotSendQueryParameter()
    {
        _fixture
            .Server.Given(Request.Create().WithPath("/pets").UsingGet().WithParam("limit", false))
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBody("[]")
            );

        var response = await _client.listPets(null, TestContext.Current.CancellationToken);
        var pets = (List<SimpleApiClient_Pet>)response.Value!;

        pets.ShouldNotBeNull();
    }

    [Fact]
    public async Task ListPets_WhenErrorOccurs_ShouldReturnDefaultError()
    {
        _fixture
            .Server.Given(Request.Create().WithPath("/pets").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.InternalServerError)
                    .WithHeader("Content-Type", "application/json")
                    .WithBody(
                        """
                        {
                          "code": 500,
                          "message": "Internal Server Error"
                        }
                        """
                    )
            );

        var response = await _client.listPets(null, TestContext.Current.CancellationToken);
        var error = (SimpleApiClient_Error)response.Value!;

        error.code.ShouldBe(500);
        error.message.ShouldBe("Internal Server Error");
    }

    [Fact]
    public async Task CreatePets_WhenValidPetProvided_ShouldReturn201Created()
    {
        _fixture
            .Server.Given(
                Request
                    .Create()
                    .WithPath("/pets")
                    .UsingPost()
                    .WithBodyAsJson(
                        """
                        {
                          "id": 3,
                          "name": "Parrot",
                          "tag": "bird"
                        }
                        """
                    )
            )
            .RespondWith(Response.Create().WithStatusCode(HttpStatusCode.Created));

        var newPet = new SimpleApiClient_Pet(3, "Parrot", "bird");
        var response = await _client.createPets(newPet, TestContext.Current.CancellationToken);

        response.ShouldBeNull();
    }

    [Fact]
    public async Task CreatePets_WhenOptionalTagIsNull_ShouldSendPetWithNullTag()
    {
        _fixture
            .Server.Given(
                Request
                    .Create()
                    .WithPath("/pets")
                    .UsingPost()
                    .WithBodyAsJson(
                        """
                        {
                          "id": 4,
                          "name": "Hamster",
                          "tag": null
                        }
                        """
                    )
            )
            .RespondWith(Response.Create().WithStatusCode(HttpStatusCode.Created));

        var petWithoutTag = new SimpleApiClient_Pet(4, "Hamster", null!);
        var response = await _client.createPets(
            petWithoutTag,
            TestContext.Current.CancellationToken
        );

        response.ShouldBeNull();
    }

    [Fact]
    public async Task CreatePets_WhenInvalidPayload_ShouldReturnDefaultError()
    {
        _fixture
            .Server.Given(Request.Create().WithPath("/pets").UsingPost())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.BadRequest)
                    .WithHeader("Content-Type", "application/json")
                    .WithBody(
                        """
                        {
                          "code": 400,
                          "message": "Invalid pet payload"
                        }
                        """
                    )
            );

        var invalidPet = new SimpleApiClient_Pet(1, "name", "tag");

        var response = await _client.createPets(invalidPet, TestContext.Current.CancellationToken);

        response.ShouldNotBeNull();
        response.code.ShouldBe(400);
        response.message.ShouldBe("Invalid pet payload");
    }

    [Fact]
    public async Task ShowPetById_WhenPetExists_ShouldReturn200WithPetDetails()
    {
        _fixture
            .Server.Given(Request.Create().WithPath("/pets/42").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBody(
                        """
                        {
                          "id": 42,
                          "name": "Fluffy",
                          "tag": "cat"
                        }
                        """
                    )
            );

        var response = await _client.showPetById("42", TestContext.Current.CancellationToken);
        var pet = (SimpleApiClient_Pet)response.Value!;

        pet.ShouldNotBeNull();
        pet.id.ShouldBe(42);
        pet.name.ShouldBe("Fluffy");
        pet.tag.ShouldBe("cat");
    }

    [Fact]
    public async Task ShowPetById_WhenPetNotFound_ShouldReturnDefaultError()
    {
        _fixture
            .Server.Given(Request.Create().WithPath("/pets/999").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.NotFound)
                    .WithHeader("Content-Type", "application/json")
                    .WithBody(
                        """
                        {
                          "code": 404,
                          "message": "Pet not found"
                        }
                        """
                    )
            );

        var response = await _client.showPetById("999", TestContext.Current.CancellationToken);
        var error = (SimpleApiClient_Error)response.Value!;

        error.code.ShouldBe(404);
        error.message.ShouldBe("Pet not found");
    }

    [Fact]
    public async Task ShowPetById_WithPathSpecialCharacters_ShouldSendExactEncodedPathSegment()
    {
        const string specialPetId = "special-pet_123.test";
        _fixture
            .Server.Given(Request.Create().WithPath($"/pets/{specialPetId}").UsingGet())
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode(HttpStatusCode.OK)
                    .WithHeader("Content-Type", "application/json")
                    .WithBody(
                        $$"""
                        {
                          "id": 123,
                          "name": "{{specialPetId}}",
                          "tag": "special"
                        }
                        """
                    )
            );

        var response = await _client.showPetById(
            specialPetId,
            TestContext.Current.CancellationToken
        );
        var pet = (SimpleApiClient_Pet)response.Value!;

        pet.ShouldNotBeNull();
        pet.name.ShouldBe(specialPetId);
    }
}
