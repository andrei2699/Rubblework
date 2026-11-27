using System.Net;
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

    // [Fact]
    // public async Task ListPets_WhenSuccessful_ShouldReturn200WithPets()
    // {
    //     // Arrange
    //     _fixture.Server
    //         .Given(Request.Create().WithPath("/pets").UsingGet())
    //         .RespondWith(
    //             Response.Create()
    //                 .WithStatusCode(HttpStatusCode.OK)
    //                 .WithHeader("Content-Type", "application/json")
    //                 .WithHeader("x-next", "http://petstore.swagger.io/v1/pets?limit=2&page=2")
    //                 .WithBody("""
    //                           [
    //                             { "id": 1, "name": "Dog", "tag": "canine" },
    //                             { "id": 2, "name": "Cat", "tag": "feline" }
    //                           ]
    //                           """)
    //         );
    //
    //     // Act
    //     var pets = await _client.ListPetsAsync(TestContext.Current.CancellationToken);
    //
    //     // Assert
    //     pets.ShouldNotBeNull();
    //     pets.Count.ShouldBe(2);
    //     pets[0].Id.ShouldBe(1);
    //     pets[0].Name.ShouldBe("Dog");
    //     pets[0].Tag.ShouldBe("canine");
    //     pets[1].Id.ShouldBe(2);
    //     pets[1].Name.ShouldBe("Cat");
    //     pets[1].Tag.ShouldBe("feline");
    // }
    //
    // [Fact]
    // public async Task ListPets_WhenErrorOccurs_ShouldReturnDefaultError()
    // {
    //     // Arrange
    //     _fixture.Server
    //         .Given(Request.Create().WithPath("/pets").UsingGet())
    //         .RespondWith(
    //             Response.Create()
    //                 .WithStatusCode(HttpStatusCode.InternalServerError)
    //                 .WithHeader("Content-Type", "application/json")
    //                 .WithBody("""
    //                           {
    //                             "code": 500,
    //                             "message": "Internal Server Error"
    //                           }
    //                           """)
    //         );
    //
    //     // Act & Assert
    //     var exception = await Should.ThrowAsync<ApiException>(async () =>
    //     {
    //         await _client.ListPetsAsync(TestContext.Current.CancellationToken);
    //     });
    //
    //     exception.StatusCode.ShouldBe(HttpStatusCode.InternalServerError);
    //     exception.Error.ShouldNotBeNull();
    //     exception.Error.Code.ShouldBe(500);
    //     exception.Error.Message.ShouldBe("Internal Server Error");
    // }
    //
    // [Fact]
    // public async Task CreatePets_WhenValidPetProvided_ShouldReturn201Created()
    // {
    //     // Arrange
    //     _fixture.Server
    //         .Given(
    //             Request.Create()
    //                 .WithPath("/pets")
    //                 .UsingPost()
    //                 .WithBody("""
    //                           {
    //                             "id": 3,
    //                             "name": "Parrot",
    //                             "tag": "bird"
    //                           }
    //                           """)
    //         )
    //         .RespondWith(
    //             Response.Create()
    //                 .WithStatusCode(HttpStatusCode.Created)
    //         );
    //
    //     var newPet = new Pet
    //     {
    //         Id = 3,
    //         Name = "Parrot",
    //         Tag = "bird"
    //     };
    //
    //     // Act
    //     await _client.CreatePetsAsync(newPet, TestContext.Current.CancellationToken);
    //
    //     // Assert
    //     // Request completed with 201 Created without throwing
    // }
    //
    // [Fact]
    // public async Task CreatePets_WhenInvalidPayload_ShouldReturnDefaultError()
    // {
    //     // Arrange
    //
    //     _fixture.Server
    //         .Given(Request.Create().WithPath("/pets").UsingPost())
    //         .RespondWith(
    //             Response.Create()
    //                 .WithStatusCode(HttpStatusCode.BadRequest)
    //                 .WithHeader("Content-Type", "application/json")
    //                 .WithBody("""
    //                           {
    //                             "code": 400,
    //                             "message": "Invalid pet payload"
    //                           }
    //                           """)
    //         );
    //
    //     var invalidPet = new Pet();
    //
    //     // Act & Assert
    //     var exception = await Should.ThrowAsync<ApiException>(async () =>
    //     {
    //         await _client.CreatePetsAsync(invalidPet, TestContext.Current.CancellationToken);
    //     });
    //
    //     exception.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    //     exception.Error.ShouldNotBeNull();
    //     exception.Error.Code.ShouldBe(400);
    //     exception.Error.Message.ShouldBe("Invalid pet payload");
    // }
    //
    // [Fact]
    // public async Task ShowPetById_WhenPetExists_ShouldReturn200WithPetDetails()
    // {
    //     // Arrange
    //     _fixture.Server
    //         .Given(Request.Create().WithPath("/pets/42").UsingGet())
    //         .RespondWith(
    //             Response.Create()
    //                 .WithStatusCode(HttpStatusCode.OK)
    //                 .WithHeader("Content-Type", "application/json")
    //                 .WithBody("""
    //                           {
    //                             "id": 42,
    //                             "name": "Fluffy",
    //                             "tag": "cat"
    //                           }
    //                           """)
    //         );
    //
    //     // Act
    //     var pet = await _client.ShowPetByIdAsync("42", TestContext.Current.CancellationToken);
    //
    //     // Assert
    //     pet.ShouldNotBeNull();
    //     pet.Id.ShouldBe(42);
    //     pet.Name.ShouldBe("Fluffy");
    //     pet.Tag.ShouldBe("cat");
    // }
    //
    // [Fact]
    // public async Task ShowPetById_WhenPetNotFound_ShouldReturnDefaultError()
    // {
    //     // Arrange
    //     _fixture.Server
    //         .Given(Request.Create().WithPath("/pets/999").UsingGet())
    //         .RespondWith(
    //             Response.Create()
    //                 .WithStatusCode(HttpStatusCode.NotFound)
    //                 .WithHeader("Content-Type", "application/json")
    //                 .WithBody("""
    //                           {
    //                             "code": 404,
    //                             "message": "Pet not found"
    //                           }
    //                           """)
    //         );
    //
    //     // Act & Assert
    //     var exception = await Should.ThrowAsync<ApiException>(async () =>
    //     {
    //         await _client.ShowPetByIdAsync("999", TestContext.Current.CancellationToken);
    //     });
    //
    //     exception.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    //     exception.Error.ShouldNotBeNull();
    //     exception.Error.Code.ShouldBe(404);
    //     exception.Error.Message.ShouldBe("Pet not found");
    // }
}
