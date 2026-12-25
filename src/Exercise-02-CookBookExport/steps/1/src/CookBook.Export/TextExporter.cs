using System.Text;
using CookBook.Domain;

namespace CookBook.Export;

public class TextExporter : IRecipeExporter
{
    public string Format => "text";

    public string Export(IReadOnlyList<Recipe> recipes)
    {
        var builder = new StringBuilder();

        foreach (var recipe in recipes)
        {
            builder.AppendLine(recipe.Name.ToUpper());

            foreach (var item in recipe.Ingredients)
                builder.AppendLine($"  {item.Ingredient.Name}: {item.Amount} {item.Unit}");
        }

        return builder.ToString();
    }
}
