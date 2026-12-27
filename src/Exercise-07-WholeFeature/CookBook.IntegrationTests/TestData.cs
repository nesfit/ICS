using CookBook.Domain.Ingredients;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.IntegrationTests;

/// <summary>
/// What is in the database when a test starts: four ingredients and five recipes. No recipe uses sugar.
/// </summary>
public class TestData
{
    public Ingredient Lemon { get; } = Ingredient.Create("Lemon").Value;
    public Ingredient Water { get; } = Ingredient.Create("Water").Value;
    public Ingredient Flour { get; } = Ingredient.Create("Flour").Value;
    public Ingredient Sugar { get; } = Ingredient.Create("Sugar").Value;

    public IReadOnlyList<Ingredient> Ingredients { get; }
    public IReadOnlyList<Recipe> Recipes { get; }

    public TestData()
    {
        Ingredients = [Lemon, Water, Flour, Sugar];
        Recipes =
        [
            CreateRecipe("Lemonade", 5, Lemon, Water),
            CreateRecipe("Lemon cake", 60, Lemon, Water, Flour),
            CreateRecipe("Pancakes", 20, Water, Flour),
            CreateRecipe("Bread", 180, Water, Flour),
            CreateRecipe("Hot water", 3, Water)
        ];
    }

    public static RecipeName Name(string value) => RecipeName.CreateObject(value).Value;

    public static RecipeDuration Minutes(int value) => RecipeDuration.CreateObject(TimeSpan.FromMinutes(value)).Value;

    public static RecipeIngredientData Entry(Guid ingredientId)
        => new(ingredientId, IngredientAmount.CreateObject(3).Value, MeasurementUnit.Pieces);

    private static Recipe CreateRecipe(string name, int minutes, params Ingredient[] ingredients)
        => Recipe.Create(Name(name), Minutes(minutes), [.. ingredients.Select(ingredient => Entry(ingredient.Id))]).Value;
}
