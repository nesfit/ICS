using CookBook.Presentation.Recipes;

namespace CookBook.Presentation.Tests;

public class RecipeDetailTests : PresentationTest
{
    [Fact]
    public async Task Tap_SendsTheIdToTheDetail()
    {
        var list = Services.GetRequiredService<RecipeListViewModel>();
        await list.LoadCommand.ExecuteAsync(null);
        var id = list.Recipes[0].Id;

        await list.GoToDetailCommand.ExecuteAsync(id);

        await Navigation.Received().GoToAsync("/detail",
            Arg.Is<IDictionary<string, object>>(parameters => parameters["Id"].Equals(id)));
    }

    [Fact]
    public async Task MarkCooked_Today_ShowsTheDayInTheHistory()
    {
        var detail = await OpenDetailAsync();

        await detail.MarkCookedCommand.ExecuteAsync(null);

        Assert.Equal([FixedTime.Today], detail.Recipe!.CookedDays);
        Assert.Null(detail.ErrorMessage);
    }

    [Fact]
    public async Task MarkCooked_Twice_ShowsErrorOfTheDomain()
    {
        var detail = await OpenDetailAsync();

        await detail.MarkCookedCommand.ExecuteAsync(null);
        await detail.MarkCookedCommand.ExecuteAsync(null);

        Assert.Equal("The recipe is already marked as cooked on this day.", detail.ErrorMessage);
        Assert.Single(detail.Recipe!.CookedDays);
    }

    [Fact]
    public async Task MarkCooked_Tomorrow_ShowsErrorOfTheDomain()
    {
        var detail = await OpenDetailAsync();
        detail.Day = FixedTime.Today.AddDays(1).ToDateTime(TimeOnly.MinValue);

        await detail.MarkCookedCommand.ExecuteAsync(null);

        Assert.Equal("The day can not be in the future.", detail.ErrorMessage);
        Assert.Empty(detail.Recipe!.CookedDays);
    }

    private async Task<RecipeDetailViewModel> OpenDetailAsync()
    {
        var list = Services.GetRequiredService<RecipeListViewModel>();
        await list.LoadCommand.ExecuteAsync(null);

        var detail = Services.GetRequiredService<RecipeDetailViewModel>();
        detail.ApplyQueryAttributes(new Dictionary<string, object> { ["Id"] = list.Recipes[0].Id });
        await detail.LoadCommand.ExecuteAsync(null);
        return detail;
    }
}
