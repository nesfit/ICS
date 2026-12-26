using CookBook.Domain.Ingredients;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Infrastructure;

namespace Lecture09.Application;

public static class SampleData
{
    public static void Add(CookBookDbContext dbContext)
    {
        var water = Ingredient.Create("Water").Value;
        var lemon = Ingredient.Create("Lemon").Value;
        var honey = Ingredient.Create("Honey").Value;
        var flour = Ingredient.Create("Flour").Value;
        dbContext.AddRange(water, lemon, honey, flour);

        dbContext.AddRange(
            CreateRecipe("Lemonade", 10, water, lemon, honey),
            CreateRecipe("Hot lemon tea", 15, water, lemon),
            CreateRecipe("Flat bread", 45, water, flour),
            CreateRecipe("Ice cubes", 180, water));
        dbContext.SaveChanges();
    }

    private static Recipe CreateRecipe(string name, int minutes, params Ingredient[] ingredients)
        => Recipe.Create(
            RecipeName.CreateObject(name).Value,
            RecipeDuration.CreateObject(TimeSpan.FromMinutes(minutes)).Value,
            ingredients.Select(x => new RecipeIngredientData(x.Id, IngredientAmount.CreateObject(1).Value, MeasurementUnit.Pieces)).ToList()).Value;
}
