using CookBook.Domain;

namespace CookBook.UnitTests;

public class RecipeTests
{
    [Fact]
    public void NewRecipe_WithValidData_HasAllValues()
    {
        var ingredient = CreateIngredient();

        var recipe = new Recipe("Lemonade", RecipeType.Drink, TimeSpan.FromMinutes(5), [ingredient]);

        Assert.Equal("Lemonade", recipe.Name);
        Assert.Equal(RecipeType.Drink, recipe.Type);
        Assert.Equal(TimeSpan.FromMinutes(5), recipe.Duration);
        Assert.Equal([ingredient], recipe.Ingredients);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("ab")]
    [InlineData("ab ")]
    public void NewRecipe_WithShortName_Throws(string name)
    {
        Assert.Throws<CookBookException>(() => CreateRecipe(name: name));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void NewRecipe_WithoutPositiveDuration_Throws(int minutes)
    {
        Assert.Throws<CookBookException>(() => CreateRecipe(minutes: minutes));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(Recipe.MaxIngredients + 1)]
    public void NewRecipe_WithWrongNumberOfIngredients_Throws(int count)
    {
        Assert.Throws<CookBookException>(() => CreateRecipe(ingredientCount: count));
    }

    [Theory]
    [InlineData(Recipe.MinIngredients)]
    [InlineData(Recipe.MaxIngredients)]
    public void NewRecipe_WithAllowedNumberOfIngredients_IsCreated(int count)
    {
        Assert.Equal(count, CreateRecipe(ingredientCount: count).Ingredients.Count);
    }

    [Fact]
    public void Rename_WithShortName_ThrowsAndKeepsOriginalName()
    {
        var recipe = CreateRecipe(name: "Lemonade");

        Assert.Throws<CookBookException>(() => recipe.Rename("x"));

        Assert.Equal("Lemonade", recipe.Name);
    }

    [Fact]
    public void AddIngredient_ToFullRecipe_Throws()
    {
        var recipe = CreateRecipe(ingredientCount: Recipe.MaxIngredients);

        Assert.Throws<CookBookException>(() => recipe.AddIngredient(CreateIngredient()));

        Assert.Equal(Recipe.MaxIngredients, recipe.Ingredients.Count);
    }

    [Fact]
    public void RemoveIngredient_WhenMoreRemain_RemovesIt()
    {
        var recipe = CreateRecipe(ingredientCount: 2);
        var ingredient = recipe.Ingredients[0];

        recipe.RemoveIngredient(ingredient);

        Assert.DoesNotContain(ingredient, recipe.Ingredients);
    }

    [Fact]
    public void RemoveIngredient_WhenItIsTheLastOne_Throws()
    {
        var recipe = CreateRecipe(ingredientCount: 1);

        Assert.Throws<CookBookException>(() => recipe.RemoveIngredient(recipe.Ingredients[0]));
    }

    [Fact]
    public void RemoveIngredient_FromAnotherRecipe_Throws()
    {
        var recipe = CreateRecipe(ingredientCount: 2);

        Assert.Throws<CookBookException>(() => recipe.RemoveIngredient(CreateIngredient()));
    }

    private static Recipe CreateRecipe(string name = "Lemonade", int minutes = 5, int ingredientCount = 1)
        => new(name, RecipeType.Drink, TimeSpan.FromMinutes(minutes),
            Enumerable.Range(0, ingredientCount).Select(_ => CreateIngredient()).ToList());

    private static RecipeIngredient CreateIngredient()
        => new(new Ingredient("Lemon"), 1, MeasurementUnit.Pieces);
}
