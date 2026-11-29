namespace Rubblework.Utils;

internal static class StringUtils
{
    internal static string CapitalizeFirstLetter(this string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value;
        }

        return char.ToUpperInvariant(value[0]) + value.Substring(1);
    }
}
