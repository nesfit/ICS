namespace CookBook.Domain;

/// <summary>
/// Keeps recipes in memory. They are lost when the application ends, version 2 saves them to a database.
/// </summary>
public class RecipeBook
{
    private readonly List<Recipe> _recipes = [];

    public event EventHandler<RecipeAddedEventArgs>? RecipeAdded;

    public void Add(Recipe recipe)
    {
        _recipes.Add(recipe);
        RecipeAdded?.Invoke(this, new RecipeAddedEventArgs(recipe));
    }

    public IReadOnlyList<Recipe> GetAll()
        => _recipes.OrderBy(recipe => recipe.Name).ToList();

    public IReadOnlyList<Recipe> FindByName(string text)
        => _recipes
            .Where(recipe => recipe.Name.Contains(text, StringComparison.OrdinalIgnoreCase))
            .OrderBy(recipe => recipe.Name)
            .ToList();
}
