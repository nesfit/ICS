using CookBook.Domain;

namespace CookBook.Export;

public class TextExporter : LineExporter
{
    public override string Format => "text";

    protected override string FormatRecipe(Recipe recipe) => recipe.Name.ToUpper();

    protected override string FormatIngredient(RecipeIngredient item)
        => $"  {item.Ingredient.Name}: {item.Amount} {item.Unit}";
}
