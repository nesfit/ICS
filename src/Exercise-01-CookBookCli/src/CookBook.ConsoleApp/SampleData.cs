using CookBook.Domain;

namespace CookBook.ConsoleApp;

internal static class SampleData
{
    public static RecipeBook CreateRecipeBook()
    {
        var lemon = new Ingredient("Lemon");
        var sugar = new Ingredient("Sugar");
        var water = new Ingredient("Water");
        var egg = new Ingredient("Egg");
        var flour = new Ingredient("Flour");
        var milk = new Ingredient("Milk");

        var recipeBook = new RecipeBook();

        recipeBook.Add(new Recipe("Lemonade", RecipeType.Drink, TimeSpan.FromMinutes(5),
        [
            new RecipeIngredient(lemon, 1, MeasurementUnit.Pieces),
            new RecipeIngredient(sugar, 2, MeasurementUnit.Tablespoon),
            new RecipeIngredient(water, 500, MeasurementUnit.Ml)
        ]));

        recipeBook.Add(new Recipe("Pancakes", RecipeType.Dessert, TimeSpan.FromMinutes(30),
        [
            new RecipeIngredient(egg, 2, MeasurementUnit.Pieces),
            new RecipeIngredient(flour, 200, MeasurementUnit.G),
            new RecipeIngredient(milk, 400, MeasurementUnit.Ml)
        ]));

        recipeBook.Add(new Recipe("Boiled eggs", RecipeType.Other, TimeSpan.FromMinutes(10),
        [
            new RecipeIngredient(egg, 3, MeasurementUnit.Pieces),
            new RecipeIngredient(water, 1000, MeasurementUnit.Ml)
        ]));

        return recipeBook;
    }
}
