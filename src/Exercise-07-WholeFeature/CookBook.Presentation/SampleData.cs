using CookBook.Domain.Ingredients;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Infrastructure;

namespace CookBook.Presentation;

/// <summary>
/// Four ingredients and five recipes, the same as in the tests of exercise 5.
/// </summary>
public static class SampleData
{
    public static void AddToEmptyDatabase(CookBookDbContext dbContext)
    {
        if (dbContext.Ingredients.Any())
            return;

        var lemon = Ingredient.Create("Lemon").Value;
        var water = Ingredient.Create("Water").Value;
        var flour = Ingredient.Create("Flour").Value;
        var sugar = Ingredient.Create("Sugar").Value;
        dbContext.AddRange(lemon, water, flour, sugar);

        dbContext.AddRange(
            CreateRecipe("Lemonade", 5, lemon, water),
            CreateRecipe("Lemon cake", 60, lemon, water, flour),
            CreateRecipe("Pancakes", 20, water, flour),
            CreateRecipe("Bread", 180, water, flour),
            CreateRecipe("Hot water", 3, water));
        dbContext.SaveChanges();
    }

    private static Recipe CreateRecipe(string name, int minutes, params Ingredient[] ingredients)
        => Recipe.Create(
            RecipeName.CreateObject(name).Value,
            RecipeDuration.CreateObject(TimeSpan.FromMinutes(minutes)).Value,
            ingredients.Select(ingredient => new RecipeIngredientData(
                ingredient.Id, IngredientAmount.CreateObject(3).Value, MeasurementUnit.Pieces)).ToList()).Value;
}
