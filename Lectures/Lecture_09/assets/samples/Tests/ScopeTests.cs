using CookBook.Domain.Recipes.ValueObjects;
using Lecture09.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Lecture09.Tests;

public class ScopeTests : ApplicationTest
{
    #region shared
    [Fact]
    public async Task SharedDbContext_SavesARefusedChange()
    {
        using var window = Services.CreateScope();
        var recipes = window.ServiceProvider.GetRequiredService<RecipeService>();
        var ingredients = window.ServiceProvider.GetRequiredService<IngredientService>();
        var lemonade = await FindAsync("Lemonade");

        var result = await recipes.UpdateAsync(lemonade.Id, NewName, AllEntries(lemonade));
        await ingredients.CreateAsync("Pepper");

        Assert.True(result.IsFailure);
        Assert.Equal("Orangeade", (await LoadAsync(lemonade.Id)).Name);
    }
    #endregion

    #region own
    [Fact]
    public async Task OwnScope_ForgetsARefusedChange()
    {
        var recipes = Services.GetRequiredService<ServiceRunner<RecipeService>>();
        var ingredients = Services.GetRequiredService<ServiceRunner<IngredientService>>();
        var lemonade = await FindAsync("Lemonade");

        var result = await recipes.RunAsync(x => x.UpdateAsync(lemonade.Id, NewName, AllEntries(lemonade)));
        await ingredients.RunAsync(x => x.CreateAsync("Pepper"));

        Assert.True(result.IsFailure);
        Assert.Equal("Lemonade", (await LoadAsync(lemonade.Id)).Name);
    }
    #endregion

    private static RecipeName NewName => RecipeName.CreateObject("Orangeade").Value;

    private static Guid[] AllEntries(RecipeDetailResponse recipe) => [.. recipe.Ingredients.Select(x => x.EntryId)];

    private async Task<RecipeDetailResponse> FindAsync(string name)
    {
        var list = await Services.GetRequiredService<ServiceRunner<RecipeService>>().RunAsync(x => x.GetListAsync());
        return await LoadAsync(list.Single(x => x.Name == name).Id);
    }

    private async Task<RecipeDetailResponse> LoadAsync(Guid id)
        => (await Services.GetRequiredService<ServiceRunner<RecipeService>>().RunAsync(x => x.GetDetailAsync(id))).Value;
}
