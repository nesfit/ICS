using CookBook.Domain.Ingredients;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Lecture05.Infrastructure;

public static class DbSeeder
{
    #region seed
    public static async Task SeedAsync(CookBookDbContext dbContext)
    {
        if (await dbContext.Recipes.AnyAsync())
            return;

        var lemon = Ingredient.Create("Lemon").Value;
        var water = Ingredient.Create("Water").Value;
        var lemonade = CreateRecipe("Lemonade", minutes: 5,
            Entry(lemon, 3, MeasurementUnit.Pieces), Entry(water, 500, MeasurementUnit.Ml));

        dbContext.AddRange(lemon, water, lemonade);
        await dbContext.SaveChangesAsync();
    }
    #endregion

    private static Recipe CreateRecipe(string name, int minutes, params RecipeIngredientData[] entries)
        => Recipe.Create(
            RecipeName.CreateObject(name).Value,
            RecipeDuration.CreateObject(TimeSpan.FromMinutes(minutes)).Value,
            entries).Value;

    private static RecipeIngredientData Entry(Ingredient ingredient, decimal amount, MeasurementUnit unit)
        => new(ingredient.Id, IngredientAmount.CreateObject(amount).Value, unit);
}
