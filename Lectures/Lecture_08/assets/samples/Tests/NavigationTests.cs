using CommunityToolkit.Mvvm.Messaging;
using Lecture08.Application;
using Lecture08.Ingredients;
using Microsoft.Maui.Controls;

namespace Lecture08.Tests;

public class NavigationTests
{
    private readonly IngredientService _service = new();
    private readonly INavigationService _navigation = Substitute.For<INavigationService>();
    private readonly WeakReferenceMessenger _messenger = new();

    #region parameters
    [Fact]
    public async Task Detail_ReceivesTheId_SentByTheList()
    {
        IDictionary<string, object> sent = null!;
        await _navigation.GoToAsync("/detail", Arg.Do<IDictionary<string, object>>(x => sent = x));
        var list = new IngredientListViewModel(_service, _navigation, _messenger);
        await list.LoadCommand.ExecuteAsync(null);

        await list.GoToDetailCommand.ExecuteAsync(list.Ingredients[0].Id);
        var detail = new IngredientDetailViewModel(_service, _navigation);
        detail.ApplyQueryAttributes(sent);
        await detail.OnAppearingAsync();

        Assert.Equal("Butter", detail.Ingredient!.Name);
    }
    #endregion

    [Fact]
    public async Task Form_WithoutId_CreatesAnIngredient()
    {
        var form = new IngredientFormViewModel(_service, _navigation, _messenger);
        await form.OnAppearingAsync();
        form.Name = "Rum";

        await form.SaveCommand.ExecuteAsync(null);

        Assert.Contains(await _service.GetListAsync(), x => x.Name == "Rum");
        await _navigation.Received().GoBackAsync();
    }

    [Fact]
    public async Task Form_WithId_ChangesTheIngredient()
    {
        var lemon = (await _service.GetListAsync()).Single(x => x.Name == "Lemon");
        var form = new IngredientFormViewModel(_service, _navigation, _messenger);
        form.ApplyQueryAttributes(new Dictionary<string, object> { ["Id"] = lemon.Id });
        await form.OnAppearingAsync();
        Assert.Equal("Lemon", form.Name);

        form.Name = "Lime";
        await form.OnAppearingAsync();
        await form.SaveCommand.ExecuteAsync(null);

        Assert.Equal("Lime", (await _service.GetDetailAsync(lemon.Id)).Value.Name);
    }

    [Fact]
    public async Task Form_ShowsTheError_AndStaysOpen()
    {
        var form = new IngredientFormViewModel(_service, _navigation, _messenger) { Name = "Lemon" };

        await form.SaveCommand.ExecuteAsync(null);

        Assert.Equal("Ingredient Lemon already exists.", form.ErrorMessage);
        await _navigation.DidNotReceive().GoBackAsync();
    }

    [Fact]
    public async Task Shell_DeliversParameters_AlsoOnTheWayBack()
    {
        Routing.RegisterRoute("//test/detail", typeof(DetailPage));
        Routing.RegisterRoute("//test/detail/edit", typeof(EditPage));
        var shell = new Shell();
        shell.Items.Add(new ShellContent { Route = "test", ContentTemplate = new DataTemplate(typeof(ContentPage)) });
        Log.Clear();

        await shell.GoToAsync("//test", false);
        await shell.GoToAsync("/detail", false, new Dictionary<string, object> { ["Id"] = 1 });
        await shell.GoToAsync("/edit", false, new Dictionary<string, object> { ["Id"] = 1 });
        await shell.GoToAsync("..", false);

        Assert.Equal(["DetailPage Id=1", "EditPage Id=1", "DetailPage Id=1"], Log);
        Assert.IsType<DetailPage>(shell.CurrentPage);
    }

    [Fact]
    public async Task TwoPagesBack_LeadsToTheList()
    {
        Routing.RegisterRoute("//two/detail", typeof(DetailPage));
        Routing.RegisterRoute("//two/detail/edit", typeof(EditPage));
        var shell = new Shell();
        shell.Items.Add(new ShellContent { Route = "two", ContentTemplate = new DataTemplate(typeof(ContentPage)) });
        await shell.GoToAsync("//two", false);
        await shell.GoToAsync("/detail", false);
        await shell.GoToAsync("/edit", false);

        await shell.GoToAsync("../..", false);

        Assert.Equal("//two", shell.CurrentState.Location.ToString());
    }

    [Fact]
    public async Task Shell_RefusesAnUnknownRoute()
    {
        var shell = new Shell();
        shell.Items.Add(new ShellContent { Route = "unknown-test", ContentTemplate = new DataTemplate(typeof(ContentPage)) });

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => shell.GoToAsync("/nowhere", false));

        Assert.Contains("unable to figure out route for", exception.Message);
    }

    private static readonly List<string> Log = [];

    private class LoggingPage : ContentPage, IQueryAttributable
    {
        public void ApplyQueryAttributes(IDictionary<string, object> query)
            => Log.Add($"{GetType().Name} {string.Join(",", query.Select(x => $"{x.Key}={x.Value}"))}");
    }

    private class DetailPage : LoggingPage;

    private class EditPage : LoggingPage;
}
