using Microsoft.OpenApi;

namespace Rubblework.OpenApi.Generation.Context;

internal static class SchemaPolymorphism
{
    public static GeneratedTypeReference GetReferenceFromSchemaReference(
        OpenApiSchemaReference reference,
        bool isNullable
    )
    {
        return new GeneratedTypeReference.Reference
        {
            Name = reference.Reference.Id ?? "TODO",
            IsNullable = isNullable,
        };
    }

    public static PolymorphicInfo? GetPolymorphicInfo(OpenApiDiscriminator? discriminator)
    {
        if (discriminator is null)
        {
            return null;
        }

        var mapping = discriminator.Mapping ?? new Dictionary<string, OpenApiSchemaReference>();
        var discriminatorMapping = mapping.ToDictionary(
            entry => entry.Key,
            entry => GetReferenceFromSchemaReference(entry.Value, false)
        );

        return new PolymorphicInfo(discriminator.PropertyName ?? "TODO", discriminatorMapping);
    }

    public static void AddImplicitDiscriminatorMapping(
        PolymorphicInfo polymorphicInfo,
        string subtypeName
    )
    {
        if (
            polymorphicInfo.DiscriminatorMapping.ContainsKey(subtypeName)
            || polymorphicInfo.DiscriminatorMapping.Values.Any(r => r.Name == subtypeName)
        )
        {
            return;
        }

        polymorphicInfo.DiscriminatorMapping.Add(
            subtypeName,
            new GeneratedTypeReference.Reference { Name = subtypeName, IsNullable = false }
        );
    }
}
