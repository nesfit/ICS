using CommunityToolkit.Mvvm.Messaging;
using Lecture08.Application;
using Lecture08.Ingredients;
using Lecture08.Layouts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Controls;

namespace Lecture08.Tests;

public class PageTests
{
    private readonly IServiceProvider _services;

    public PageTests()
    {
        var services = new ServiceCollection();
        MauiProgram.AddServices(services);
        services.AddSingleton(Substitute.For<INavigationService>());
        _services = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true });
    }

    [Fact]
    public void EverySampleOfLayoutsCanBeCreated()
    {
        foreach (var create in GalleryPage.Samples.Values)
            Assert.NotNull(((ContentPage)create()).Content);
    }

    [Fact]
    public void XamlAndCodeCreateTheSameObjects()
        => Assert.Equal(Describe(new StacksPage()), Describe(new SamePage()));

    [Fact]
    public void PickerShowsTheCategoryAndChangesIt()
    {
        var viewModel = _services.GetRequiredService<IngredientFormViewModel>();
        var picker = new IngredientFormPage(viewModel).FindByName<Picker>("CategoryPicker");
        Assert.Equal(IngredientCategory.Other, picker.SelectedItem);

        picker.SelectedItem = IngredientCategory.Fruit;

        Assert.Equal(IngredientCategory.Fruit, viewModel.Category);
    }

    [Fact]
    public async Task ButtonInARow_CallsTheCommandOfThePage()
    {
        var viewModel = _services.GetRequiredService<IngredientListViewModel>();
        var page = new IngredientListPage(viewModel);
        await viewModel.LoadCommand.ExecuteAsync(null);
        var list = page.FindByName<CollectionView>("List");
        var salt = viewModel.Ingredients.Single(x => x.Name == "Salt");

        var row = (Grid)list.ItemTemplate.CreateContent();
        row.BindingContext = salt;
        list.AddLogicalChild(row);
        var delete = row.Children.OfType<Button>().Single();
        delete.SendClicked();

        Assert.Equal(salt.Id, delete.CommandParameter);
        Assert.DoesNotContain(viewModel.Ingredients, x => x.Name == "Salt");
    }

    private static List<string> Describe(IVisualTreeElement element) =>
    [
        $"{element.GetType().Name.Replace("SamePage", "StacksPage")} {(element as Label)?.Text}{(element as Button)?.Text} {(element as VisualElement)?.BackgroundColor}",
        .. element.GetVisualChildren().SelectMany(Describe)
    ];
}
