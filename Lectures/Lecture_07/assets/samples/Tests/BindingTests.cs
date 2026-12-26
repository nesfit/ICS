using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;

namespace Lecture07.Tests;

public class BindingTests
{
    private static Label CreateLabel(object viewModel, string property)
    {
        var label = new Label { BindingContext = viewModel };
        label.SetBinding(Label.TextProperty, new Binding(property));
        return label;
    }

    [Fact]
    public void Typing_ChangesViewModel()
    {
        var viewModel = new Plain.IngredientFormViewModel();
        var page = new Plain.IngredientFormPage(viewModel);

        page.FindByName<Entry>("NameEntry").Text = "Lemon";

        Assert.Equal("Lemon", viewModel.Name);
    }

    [Fact]
    public void PlainProperty_DoesNotRedraw()
    {
        var viewModel = new Plain.IngredientFormViewModel { Name = "Lemon" };
        var page = new Plain.IngredientFormPage(viewModel);

        viewModel.Clear();

        Assert.Equal("", viewModel.Name);
        Assert.Equal("Lemon", page.FindByName<Label>("NameLabel").Text);
        Assert.Equal("Lemon", page.FindByName<Entry>("NameEntry").Text);
    }

    [Fact]
    public void ManualNotification_Redraws()
    {
        var viewModel = new Manual.IngredientFormViewModel();
        var label = CreateLabel(viewModel, nameof(viewModel.Name));

        viewModel.Name = "Lemon";

        Assert.Equal("Lemon", label.Text);
    }

    [Fact]
    public void SameValue_IsNotAnnounced()
    {
        var manual = new Manual.IngredientFormViewModel();
        var generated = new Generated.IngredientFormViewModel();
        var count = 0;
        manual.PropertyChanged += (_, _) => count++;
        generated.PropertyChanged += (_, _) => count++;

        manual.Name = "";
        generated.Name = "";

        Assert.Equal(0, count);
    }

    [Fact]
    public void GeneratedNotification_Redraws()
    {
        var viewModel = new Generated.IngredientFormViewModel();
        var label = CreateLabel(viewModel, nameof(viewModel.Name));

        viewModel.Name = "Lemon";

        Assert.Equal("Lemon", label.Text);
    }

    [Fact]
    public void ComputedProperty_WithoutNotification_StaysOld()
    {
        var viewModel = new Generated.ForgottenViewModel();
        var label = CreateLabel(viewModel, nameof(viewModel.Title));

        viewModel.Name = "Lemon";

        Assert.Equal("New ingredient: ", label.Text);
        Assert.Equal("New ingredient: Lemon", viewModel.Title);
    }

    [Fact]
    public void ComputedProperty_WithNotification_Redraws()
    {
        var viewModel = new Generated.TitleViewModel();
        var label = CreateLabel(viewModel, nameof(viewModel.Title));

        viewModel.Name = "Lemon";

        Assert.Equal("New ingredient: Lemon", label.Text);
    }

    [Fact]
    public void BindingToUnknownProperty_ShowsNothing()
    {
        var label = CreateLabel(new Generated.IngredientFormViewModel { Name = "Lemon" }, "Nam");

        Assert.True(string.IsNullOrEmpty(label.Text));
    }

    [Fact]
    public void OneTime_ReadsTheValueOnce()
    {
        var viewModel = new Generated.IngredientFormViewModel { Name = "Lemon" };
        var label = new Label { BindingContext = viewModel };
        label.SetBinding(Label.TextProperty, new Binding("Name", BindingMode.OneTime));

        viewModel.Name = "Salt";

        Assert.Equal("Lemon", label.Text);
    }

    [Fact]
    public void DefaultMode_DependsOnTheProperty()
    {
        Assert.Equal(BindingMode.TwoWay, Entry.TextProperty.DefaultBindingMode);
        Assert.Equal(BindingMode.OneWay, Label.TextProperty.DefaultBindingMode);
    }

    private static VerticalStackLayout CreateList(IEnumerable<string> items)
    {
        var layout = new VerticalStackLayout();
        BindableLayout.SetItemTemplate(layout, new DataTemplate(() => new Label()));
        BindableLayout.SetItemsSource(layout, items);
        return layout;
    }

    [Fact]
    public void List_DoesNotAnnounceNewItem()
    {
        List<string> items = ["Lemon"];
        var layout = CreateList(items);

        items.Add("Salt");

        Assert.Single(layout.Children);
    }

    [Fact]
    public void ObservableCollection_AnnouncesNewItem()
    {
        ObservableCollection<string> items = ["Lemon"];
        var layout = CreateList(items);

        items.Add("Salt");

        Assert.Equal(2, layout.Children.Count);
    }

    private class Item
    {
        public required string Name { get; set; }
    }

    [Fact]
    public void ObservableCollection_DoesNotAnnounceChangeInsideAnItem()
    {
        ObservableCollection<Item> items = [new() { Name = "Lemon" }];
        var count = 0;
        items.CollectionChanged += (_, _) => count++;

        items[0].Name = "Salt";
        Assert.Equal(0, count);

        items[0] = new Item { Name = "Pepper" };
        Assert.Equal(1, count);
    }

    [Fact]
    public void EmptyEntry_HasNullText() => Assert.Null(new Entry().Text);
}
