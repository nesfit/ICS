using System.Text;
using CookBook.Domain;

namespace CookBook.Export;

// What formats made of lines have in common. A derived class decides only how one line looks.
public abstract class LineExporter : IRecipeExporter
{
    public abstract string Format { get; }

    public string Export(IReadOnlyList<Recipe> recipes)
    {
        var builder = new StringBuilder();

        foreach (var recipe in recipes)
        {
            builder.AppendLine(FormatRecipe(recipe));

            foreach (var item in recipe.Ingredients)
                builder.AppendLine(FormatIngredient(item));
        }

        return builder.ToString();
    }

    protected abstract string FormatRecipe(Recipe recipe);

    protected virtual string FormatIngredient(RecipeIngredient item)
        => $"- {item.Ingredient.Name}: {item.Amount} {item.Unit}";
}
