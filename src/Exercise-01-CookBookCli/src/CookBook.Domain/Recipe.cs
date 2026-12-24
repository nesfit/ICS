namespace CookBook.Domain;

// Business rules:
// - name has at least 3 characters
// - duration is positive
// - recipe has 1-10 ingredients
//
// The rules are checked here, so nobody can create a recipe that breaks them.
public class Recipe
{
    public const int MinNameLength = 3;
    public const int MinIngredients = 1;
    public const int MaxIngredients = 10;

    // The list is private. Others can read the ingredients, but change them only by the methods below.
    private readonly List<RecipeIngredient> _ingredients = [];

    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; private set; }
    public RecipeType Type { get; }
    public TimeSpan Duration { get; }
    public IReadOnlyList<RecipeIngredient> Ingredients => _ingredients.AsReadOnly();

    public Recipe(string name, RecipeType type, TimeSpan duration, IReadOnlyCollection<RecipeIngredient> ingredients)
    {
        CheckName(name);

        if (duration <= TimeSpan.Zero)
            throw new CookBookException("Recipe duration must be positive.");

        if (ingredients.Count < MinIngredients)
            throw new CookBookException($"Recipe must have at least {MinIngredients} ingredient.");

        Name = name;
        Type = type;
        Duration = duration;

        foreach (var ingredient in ingredients)
            AddIngredient(ingredient);
    }

    public void Rename(string newName)
    {
        CheckName(newName);
        Name = newName;
    }

    public void AddIngredient(RecipeIngredient ingredient)
    {
        if (_ingredients.Count >= MaxIngredients)
            throw new CookBookException($"Recipe can have at most {MaxIngredients} ingredients.");

        _ingredients.Add(ingredient);
    }

    public void RemoveIngredient(RecipeIngredient ingredient)
    {
        if (!_ingredients.Contains(ingredient))
            throw new CookBookException("The ingredient is not in the recipe.");

        if (_ingredients.Count == MinIngredients)
            throw new CookBookException($"Recipe must have at least {MinIngredients} ingredient.");

        _ingredients.Remove(ingredient);
    }

    private static void CheckName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < MinNameLength)
            throw new CookBookException($"Recipe name must have at least {MinNameLength} characters.");
    }
}
