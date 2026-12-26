using Lecture09.Controls;
using Lecture09.Recipes;
using Lecture09.Services;
using Lecture09.Settings;
using Lecture09.Traps;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Lecture09.Tests;

// Application.Current, the theme and the language are common for the whole process.
// All tests that use them are in one class, so they do not run at the same time.
public class PageTests : ApplicationTest
{
    private readonly App _app;

    public PageTests()
    {
        _app = new App(Services);
        _app.UserAppTheme = AppTheme.Light;
        Translator.Instance.ChangeLanguage("en");
    }

    [Fact]
    public void EveryPageCanBeCreated()
    {
        Assert.NotNull(Services.GetRequiredService<RecipeListPage>().Content);
        Assert.NotNull(Services.GetRequiredService<RecipeFormPage>().Content);
        Assert.NotNull(Services.GetRequiredService<SettingsPage>().Content);
        Assert.NotNull(Services.GetRequiredService<AppShell>());
    }

    [Fact]
    public void ImplicitStyle_IsUsedForDerivedPages_OnlyWithApplyToDerivedTypes()
    {
        var page = Services.GetRequiredService<SettingsPage>();
        Assert.Equal(20, page.Padding.Left);

        var resources = new ResourceDictionary
        {
            new Style(typeof(ContentPage)) { Setters = { new Setter { Property = Page.PaddingProperty, Value = new Microsoft.Maui.Thickness(5) } } }
        };
        Microsoft.Maui.Controls.Application.Current = null;
        Assert.Equal(5, new ContentPage { Resources = resources }.Padding.Left);
        Assert.Equal(0, new DerivedPage { Resources = resources }.Padding.Left);
    }

    private class DerivedPage : ContentPage;

    [Fact]
    public void ImplicitStyle_IsUsedAlsoBelowAStyleWithAKey()
    {
        var button = new Button { Style = (Style)_app.Resources["DangerButton"] };
        _ = new ContentPage { Parent = _app, Content = button };

        Assert.Equal(6, button.CornerRadius);
        Assert.Equal(Colors.White, button.TextColor);
        Assert.Equal(_app.Resources["ErrorLight"], button.BackgroundColor);
    }

    [Fact]
    public void ValueOnTheControl_WinsOverTheStyle()
    {
        var button = new Button { CornerRadius = 1, Style = (Style)_app.Resources["PrimaryButton"] };

        Assert.Equal(1, button.CornerRadius);
    }

    [Fact]
    public void Theme_ChangesTheOpenPage()
    {
        var viewModel = Services.GetRequiredService<SettingsViewModel>();
        var page = new SettingsPage(viewModel) { Parent = _app };
        Assert.Equal(_app.Resources["PageLight"], page.BackgroundColor);

        viewModel.IsDark = true;

        Assert.Equal(_app.Resources["PageDark"], page.BackgroundColor);
    }

    [Fact]
    public void DynamicResource_FollowsTheChange_StaticDoesNot()
    {
        var page = new ResourcesPage();

        page.ChangeColor();

        Assert.Equal(Colors.Khaki, page.FindByName<Label>("StaticLabel").BackgroundColor);
        Assert.Equal(Colors.LightGreen, page.FindByName<Label>("DynamicLabel").BackgroundColor);
    }

    [Fact]
    public void Language_ChangesTheOpenPage()
    {
        var page = Services.GetRequiredService<SettingsPage>();
        Assert.Equal("Settings", page.Title);

        Translator.Instance.ChangeLanguage("cs");

        Assert.Equal("Nastavení", page.Title);
    }

    [Fact]
    public async Task Form_ShowsTheErrorOfTheDomain_InTheChosenLanguage()
    {
        Translator.Instance.ChangeLanguage("cs");
        var form = await OpenFormAsync();
        foreach (var entry in form.Ingredients.ToList())
            form.RemoveCommand.Execute(entry);

        await form.SaveCommand.ExecuteAsync(null);

        Assert.Equal("Recept musí mít alespoň jednu ingredienci.", form.ErrorMessage);
        await Navigation.DidNotReceive().GoBackAsync();
    }

    #region field
    [Fact]
    public async Task Field_WritesIntoTheViewModel_AndShowsItsError()
    {
        var form = await OpenFormAsync();
        var field = new RecipeFormPage(form).FindByName<FormField>("NameField");
        Assert.Equal("Flat bread", field.Text);

        field.FindByName<Entry>("Input").Text = "X";
        await form.SaveCommand.ExecuteAsync(null);

        Assert.Equal("X", form.Name);
        Assert.True(field.FindByName<Label>("ErrorLabel").IsVisible);
    }
    #endregion

    [Fact]
    public void OneWayProperty_DoesNotReturnTheText()
    {
        var user = new CurrentUser { Name = "Eva" };
        var field = new BrokenField { BindingContext = user };
        field.SetBinding(BrokenField.TextProperty, nameof(CurrentUser.Name));
        Assert.Equal("Eva", field.Text);

        field.Text = "Adam";

        Assert.Equal("Eva", user.Name);
    }

    [Fact]
    public void ControlWithItsOwnContext_DoesNotSeeTheViewModel()
    {
        var user = new CurrentUser { Name = "Eva" };
        var field = new BrokenField();
        field.SetBinding(BrokenField.TextProperty, nameof(CurrentUser.Name));
        _ = new ContentPage { BindingContext = user, Content = field };

        Assert.NotEqual("Eva", field.Text);
        Assert.Same(field, field.BindingContext);
    }

    [Fact]
    public void CurrentUser_IsOneForAllScreens()
        => Assert.Same(Services.GetRequiredService<CurrentUser>(), Services.CreateScope().ServiceProvider.GetRequiredService<CurrentUser>());

    private async Task<RecipeFormViewModel> OpenFormAsync()
    {
        var list = Services.GetRequiredService<RecipeListViewModel>();
        await list.OnAppearingAsync();
        var form = Services.GetRequiredService<RecipeFormViewModel>();
        form.ApplyQueryAttributes(new Dictionary<string, object> { ["Id"] = list.Recipes[0].Id });
        await form.OnAppearingAsync();
        return form;
    }
}
