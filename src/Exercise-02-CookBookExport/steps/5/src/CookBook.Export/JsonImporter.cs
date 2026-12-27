using System.Text.Json;
using System.Text.Json.Serialization;
using CookBook.Domain;

namespace CookBook.Export;

public class JsonImporter
{
    private static readonly JsonSerializerOptions Options = new()
    {
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public IReadOnlyList<Recipe> Import(string json)
    {
        try
        {
            List<Recipe> recipes = [];

            foreach (var record in JsonSerializer.Deserialize<List<RecipeRecord?>>(json, Options) ?? [])
                recipes.Add(ToRecipe(record ?? throw new CookBookException("The file contains an empty recipe.")));

            return recipes;
        }
        catch (JsonException exception)
        {
            throw new CookBookException("The file does not contain recipes in JSON.", exception);
        }
    }

    // The constructors check the rules, so a wrong recipe can not get in from a file either.
    private static Recipe ToRecipe(RecipeRecord record)
    {
        List<RecipeIngredient> ingredients = [];

        foreach (IngredientRecord? item in record.Ingredients)
        {
            if (item is null)
                throw new CookBookException("The file contains an empty ingredient.");

            ingredients.Add(new RecipeIngredient(new Ingredient(item.Name), item.Amount, item.Unit));
        }

        return new Recipe(record.Name, record.Type, TimeSpan.FromMinutes(record.Minutes), ingredients);
    }
}
