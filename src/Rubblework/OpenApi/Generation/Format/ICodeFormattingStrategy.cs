namespace Rubblework.OpenApi.Generation.Format;

internal interface ICodeFormattingStrategy
{
    string Format(string source);
}
