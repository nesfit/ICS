using CookBook.Domain.Ingredients;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.Domain.UnitTests;

public class RecipeTests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(10, true)]
    [InlineData(11, false)]
    public void Create_ChecksNumberOfIngredients(int count, bool expectedSuccess)
    {
        Assert.Equal(expectedSuccess, CreateRecipe(count).IsSuccess);
    }

    [Fact]
    public void Recipe_KeepsItsIdentityAfterRename()
    {
        var recipe = CreateRecipe(1).Value;
        var id = recipe.Id;

        recipe.UpdateName(RecipeName.CreateObject("Pancakes").Value);

        Assert.Equal(id, recipe.Id);
        Assert.Equal("Pancakes", recipe.Name.Value);
    }

    [Fact]
    public void AddIngredient_ToFullRecipe_FailsAndChangesNothing()
    {
        var recipe = CreateRecipe(Recipe.MaxIngredients).Value;

        var result = recipe.AddIngredient(Guid.NewGuid(), IngredientAmount.CreateObject(1).Value, MeasurementUnit.G);

        Assert.True(result.IsFailure);
        Assert.Equal(Recipe.MaxIngredients, recipe.Ingredients.Count);
    }

    [Fact]
    public void RemoveIngredient_WhenItIsTheLastOne_FailsAndKeepsIt()
    {
        var recipe = CreateRecipe(1).Value;

        var result = recipe.RemoveIngredientByEntryId(recipe.Ingredients.Single().Id);

        Assert.True(result.IsFailure);
        Assert.Single(recipe.Ingredients);
    }

    [Fact]
    public void RemoveIngredient_WhenMoreRemain_RemovesIt()
    {
        var recipe = CreateRecipe(2).Value;
        var entry = recipe.Ingredients.First();

        Assert.True(recipe.RemoveIngredientByEntryId(entry.Id).IsSuccess);

        Assert.DoesNotContain(entry, recipe.Ingredients);
    }

    [Fact]
    public void RemoveIngredient_ThatIsNotInTheRecipe_Fails()
    {
        Assert.True(CreateRecipe(2).Value.RemoveIngredientByEntryId(Guid.NewGuid()).IsFailure);
    }

    [Fact]
    public void Ingredient_WithoutName_CanNotBeCreated()
    {
        Assert.True(Ingredient.Create(" ").IsFailure);
    }

    private static Result<Recipe> CreateRecipe(int ingredientCount)
        => Recipe.Create(
            RecipeName.CreateObject("Lemonade").Value,
            RecipeDuration.CreateObject(TimeSpan.FromMinutes(5)).Value,
            Enumerable.Range(0, ingredientCount)
                .Select(_ => new RecipeIngredientData(Guid.NewGuid(), IngredientAmount.CreateObject(1).Value, MeasurementUnit.Pieces))
                .ToList());
}
