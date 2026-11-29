namespace Rubblework.OpenApi.Generation.Context;

// TODO: handle enums and special values in the enums

internal union GeneratedType(Primitive, Record, Array, VoidType, Union) : IGeneratedType
{
    public string GetTypeName()
    {
        return this switch
        {
            Record record => record.GetTypeName(),
            Union union => union.GetTypeName(),
            Primitive primitive => primitive.GetTypeName(),
            Array array => array.GetTypeName(),
            VoidType voidType => voidType.GetTypeName(),
        };
    }
}
