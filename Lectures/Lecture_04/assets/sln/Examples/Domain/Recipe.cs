namespace Examples.Domain;

public class Recipe
{
    public const int MaxIngredients = 10;

    private readonly List<RecipeIngredient> _ingredients = [];

    private Recipe(Guid id, RecipeName name, DateTimeOffset createdAt)
    {
        Id = id;
        Name = name;
        CreatedAt = createdAt;
    }

    public Guid Id { get; }
    public RecipeName Name { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public IReadOnlyList<RecipeIngredient> Ingredients => _ingredients;

    public static Result<Recipe> Create(RecipeName name, IReadOnlyCollection<Guid> ingredientIds, DateTimeOffset createdAt)
    {
        if (ingredientIds.Count is 0 or > MaxIngredients)
            return Result<Recipe>.Failure("Recipe.Ingredients", $"A recipe has 1-{MaxIngredients} ingredients.");

        var recipe = new Recipe(Guid.NewGuid(), name, createdAt);
        recipe._ingredients.AddRange(ingredientIds.Select(id => new RecipeIngredient(id)));
        return Result<Recipe>.Success(recipe);
    }

    public void UpdateName(RecipeName name) => Name = name;

    public Result RemoveIngredient(Guid ingredientId)
    {
        if (_ingredients.All(ingredient => ingredient.IngredientId == ingredientId))
            return Result.Failure("Recipe.Ingredients", "The last ingredient can not be removed.");

        _ingredients.RemoveAll(ingredient => ingredient.IngredientId == ingredientId);
        return Result.Success();
    }

    #region is-new
    public bool IsNew(DateTimeOffset now)
        => now - CreatedAt < TimeSpan.FromDays(7);
    #endregion
}

public class RecipeIngredient
{
    internal RecipeIngredient(Guid ingredientId) => IngredientId = ingredientId;

    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid IngredientId { get; private set; }
}

public class Ingredient(string name)
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = name;
}
