using CookBook.Presentation.Recipes;

namespace CookBook.Presentation.Tests;

public class PageTests : PresentationTest
{
    // A mistake in XAML that the compiler does not find ends here with an exception.
    [Fact]
    public void EveryPageCanBeCreated()
    {
        _ = new App(Services);

        Assert.NotNull(Services.GetRequiredService<AppShell>());
        Assert.NotNull(Services.GetRequiredService<RecipeListPage>().Content);
        Assert.NotNull(Services.GetRequiredService<RecipeFormPage>().Content);
        Assert.NotNull(Services.GetRequiredService<RecipeDetailPage>().Content);
    }
}
