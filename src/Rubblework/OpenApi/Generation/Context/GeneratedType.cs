namespace Rubblework.OpenApi.Generation.Context;

internal union Primitive(string);

internal union Array(string);

internal union VoidType(string);

// TODO: handle enums and special values in the enums
internal union GeneratedType(Primitive, Record, Array, VoidType)
{
    public string GetTypeName()
    {
        return this switch
        {
            Record(var name, _) => name,
            Primitive primitive => primitive switch
            {
                string s => s,
            },
            Array array => array switch
            {
                string s => s,
            },
            VoidType => "void",
        };
    }
}
