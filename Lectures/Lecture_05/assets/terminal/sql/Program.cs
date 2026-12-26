using Microsoft.EntityFrameworkCore;

using var dbContext = new CookBookDbContext();

var recipe = dbContext.Recipes
    .Single(recipe => recipe.Name == "Lemonade");

Console.WriteLine($"{recipe.Name}: {recipe.Ingredients.Count} ingredients");
