using System.Text.Json;
using System.Text.Json.Serialization;
using CookBook.Domain;

namespace CookBook.Export;

public class JsonExporter : IRecipeExporter
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public string Format => "json";

    public string Export(IReadOnlyList<Recipe> recipes)
    {
        List<RecipeRecord> records = [];

        foreach (var recipe in recipes)
            records.Add(ToRecord(recipe));

        return JsonSerializer.Serialize(records, Options);
    }

    private static RecipeRecord ToRecord(Recipe recipe)
    {
        List<IngredientRecord> ingredients = [];

        foreach (var item in recipe.Ingredients)
            ingredients.Add(new IngredientRecord(item.Ingredient.Name, item.Amount, item.Unit));

        return new RecipeRecord(recipe.Name, recipe.Type, recipe.Duration.TotalMinutes, ingredients);
    }
}
