using CookBook.Domain;

namespace CookBook.Export;

public interface IRecipeExporter
{
    string Format { get; }

    string Export(IReadOnlyList<Recipe> recipes);
}
