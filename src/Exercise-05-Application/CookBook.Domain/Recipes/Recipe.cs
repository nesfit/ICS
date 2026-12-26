using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.Errors;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Domain.Shared;

namespace CookBook.Domain.Recipes;

// business rules:
// - name has at least 3 characters (RecipeName)
// - duration is positive (RecipeDuration)
// - recipe has 1-10 ingredients
//   - ingredient amount is positive (IngredientAmount)
public record Recipe : EntityBase, IAggregateRoot
{
    public const int MinIngredients = 1;
    public const int MaxIngredients = 10;

    private readonly List<RecipeIngredient> _ingredients = [];

    public RecipeName Name { get; private set; }
    public RecipeDuration Duration { get; }
    public IReadOnlyCollection<RecipeIngredient> Ingredients => _ingredients.AsReadOnly();

    private Recipe(Guid id, RecipeName name, RecipeDuration duration) : base(id)
    {
        Name = name;
        Duration = duration;
    }

    public static Result<Recipe> Create(
        RecipeName name,
        RecipeDuration duration,
        IReadOnlyCollection<RecipeIngredientData> ingredients)
    {
        if (ingredients.Count < MinIngredients)
            return Result.Failure<Recipe>(RecipeErrors.RecipeMinimumNumberOfIngredientsError());

        var recipe = new Recipe(Guid.NewGuid(), name, duration);

        foreach (var ingredient in ingredients)
        {
            var addResult = recipe.AddIngredient(ingredient.IngredientId, ingredient.Amount, ingredient.Unit);
            if (addResult.IsFailure)
                return Result.Failure<Recipe>(addResult.Error);
        }

        return Result.Success(recipe);
    }

    public Result UpdateName(RecipeName newName)
    {
        Name = newName;
        return Result.Success();
    }

    public Result<Guid> AddIngredient(Guid ingredientId, IngredientAmount amount, MeasurementUnit unit)
    {
        if (_ingredients.Count >= MaxIngredients)
            return Result.Failure<Guid>(RecipeErrors.RecipeMaximumNumberOfIngredientsError());

        var entry = new RecipeIngredient(ingredientId, amount, unit);
        _ingredients.Add(entry);

        return Result.Success(entry.Id);
    }

    public Result RemoveIngredientByEntryId(Guid entryId)
    {
        var idx = _ingredients.FindIndex(i => i.Id == entryId);

        if (idx < 0)
            return Result.Failure(RecipeErrors.RecipeIngredientByEntryIdNotFoundError(entryId));

        if (_ingredients.Count == MinIngredients)
            return Result.Failure(RecipeErrors.RecipeMinimumNumberOfIngredientsError());

        _ingredients.RemoveAt(idx);
        return Result.Success();
    }
}
