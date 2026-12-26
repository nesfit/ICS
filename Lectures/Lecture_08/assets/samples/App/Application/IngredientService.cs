namespace Lecture08.Application;

public enum IngredientCategory
{
    Fruit,
    Spice,
    Dairy,
    Other
}

public record IngredientListResponse(Guid Id, string Name, IngredientCategory Category, int RecipeCount);

public record IngredientDetailResponse(Guid Id, string Name, string Description, IngredientCategory Category, int RecipeCount);

/// <summary>
/// Has the shape of the service from exercise 5. The data are only in memory, because this sample is about screens.
/// </summary>
public class IngredientService
{
    private readonly List<IngredientDetailResponse> _items =
    [
        new(Guid.NewGuid(), "Butter", "Unsalted, 82 % of fat.", IngredientCategory.Dairy, 3),
        new(Guid.NewGuid(), "Cinnamon", "Ground bark of a tree.", IngredientCategory.Spice, 1),
        new(Guid.NewGuid(), "Flour", "Plain wheat flour.", IngredientCategory.Other, 5),
        new(Guid.NewGuid(), "Honey", "From the forest.", IngredientCategory.Other, 0),
        new(Guid.NewGuid(), "Lemon", "Sour yellow fruit.", IngredientCategory.Fruit, 2),
        new(Guid.NewGuid(), "Milk", "Whole milk.", IngredientCategory.Dairy, 4),
        new(Guid.NewGuid(), "Salt", "Sea salt.", IngredientCategory.Spice, 0),
        new(Guid.NewGuid(), "Strawberry", "Best in June.", IngredientCategory.Fruit, 1),
    ];

    public Task<List<IngredientListResponse>> GetListAsync()
        => Task.FromResult(_items
            .OrderBy(x => x.Name)
            .Select(x => new IngredientListResponse(x.Id, x.Name, x.Category, x.RecipeCount))
            .ToList());

    public Task<Result<IngredientDetailResponse>> GetDetailAsync(Guid id)
    {
        var item = _items.SingleOrDefault(x => x.Id == id);
        return Task.FromResult(item is null ? Result.Failure<IngredientDetailResponse>(NotFound) : Result.Success(item));
    }

    public Task<Result<Guid>> CreateAsync(string name, string description, IngredientCategory category)
    {
        if (Check(Guid.Empty, name) is { } error)
            return Task.FromResult(Result.Failure<Guid>(error));

        var item = new IngredientDetailResponse(Guid.NewGuid(), name, description, category, RecipeCount: 0);
        _items.Add(item);
        return Task.FromResult(Result.Success(item.Id));
    }

    public Task<Result> UpdateAsync(Guid id, string name, string description, IngredientCategory category)
    {
        var index = _items.FindIndex(x => x.Id == id);
        if (index < 0)
            return Task.FromResult(Result.Failure(NotFound));
        if (Check(id, name) is { } error)
            return Task.FromResult(Result.Failure(error));

        _items[index] = _items[index] with { Name = name, Description = description, Category = category };
        return Task.FromResult(Result.Success());
    }

    public Task<Result> DeleteAsync(Guid id)
    {
        var item = _items.SingleOrDefault(x => x.Id == id);
        if (item is null)
            return Task.FromResult(Result.Failure(NotFound));
        if (item.RecipeCount > 0)
            return Task.FromResult(Result.Failure(new Error("Ingredients.IsUsed", $"{item.Name} is used in recipes: {item.RecipeCount}.")));

        _items.Remove(item);
        return Task.FromResult(Result.Success());
    }

    private static Error NotFound => new("Ingredients.NotFound", "The ingredient no longer exists.");

    private Error? Check(Guid id, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return new Error("Ingredients.NameEmpty", "The name is empty.");

        return _items.Any(x => x.Name == name && x.Id != id)
            ? new Error("Ingredients.NameExists", $"Ingredient {name} already exists.")
            : null;
    }
}
