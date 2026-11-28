namespace Rubblework.OpenApi.Generation.Context;

internal union StringOrRecord(string, Record)
{
    public string GetTypeName()
    {
        return this switch
        {
            Record(var name, _) => name,
            string s => s,
        };
    }
}
