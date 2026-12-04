# Rubblework

Strongly typed, compile-time OpenAPI client generator for .NET.

Rubblework uses Roslyn Source Generators to turn OpenAPI specifications into type-safe HTTP clients.

## Features

- **Compile-Time Generation**: Generates strongly typed clients and DTO models directly from OpenAPI 3.x (JSON/YAML) specifications.
- **Zero Heavy Runtime Dependencies**: Generated code relies exclusively on standard .NET `HttpClient` and `System.Text.Json`.
- **Typed Enums**: Generates string and integer enums, preserving string enum wire values during JSON serialization and deserialization.

## Getting Started

### 1. Install the Package

Add the Rubblework package to your project:

```shell
dotnet add package Rubblework
```

Or reference it in your `.csproj`:

```xml
<ItemGroup>
  <PackageReference Include="Rubblework" Version="x.x.x" PrivateAssets="all" />
</ItemGroup>
```

### 2. Include the OpenAPI Specification

Add your OpenAPI spec (JSON or YAML) to your `.csproj` as an `AdditionalFiles` item:

```xml
<ItemGroup>
  <AdditionalFiles Include="OpenApi/simple-api.json" />
</ItemGroup>
```

### 3. Declare a Partial Client

Decorate a partial class with the `[GeneratedClient]` attribute pointing to your spec path:

```csharp
namespace MyApp;

[GeneratedClient(Path = "OpenApi/simple-api.json")]
public partial class SimpleApiClient;
```

### 4. Use the Generated Client

Instantiate the client with an `HttpClient` and invoke the generated API methods:

```csharp
var httpClient = new HttpClient { BaseAddress = new Uri("https://api.example.com") };
var client = new SimpleApiClient(httpClient);

var pets = await client.ListPetsAsync(cancellationToken);
```

---
