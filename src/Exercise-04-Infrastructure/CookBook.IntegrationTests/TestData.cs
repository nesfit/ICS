using CookBook.Domain.Ingredients;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.IntegrationTests;

public static class TestData
{
    public static Ingredient CreateIngredient(string name) => Ingredient.Create(name).Value;

    public static Recipe CreateRecipe(string name, params Ingredient[] ingredients)
        => Recipe.Create(
            RecipeName.CreateObject(name).Value,
            RecipeDuration.CreateObject(TimeSpan.FromMinutes(5)).Value,
            [.. ingredients.Select(ingredient => new RecipeIngredientData(ingredient.Id, Amount(3), MeasurementUnit.Pieces))]).Value;

    private static IngredientAmount Amount(decimal value) => IngredientAmount.CreateObject(value).Value;
}
