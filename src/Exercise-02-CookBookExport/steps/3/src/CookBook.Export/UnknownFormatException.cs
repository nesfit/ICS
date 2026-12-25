using CookBook.Domain;

namespace CookBook.Export;

public class UnknownFormatException(string format)
    : CookBookException($"The format '{format}' is not known.")
{
    public string Format { get; } = format;
}
