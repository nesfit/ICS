namespace Lecture07.Application;

public record IngredientListResponse(Guid Id, string Name, int RecipeCount);

public interface IIngredientRepository
{
    Task<List<IngredientListResponse>> GetListAsync();
    void Add(Ingredient ingredient);
    void Delete(Guid id);
}

/// <summary>
/// A small service of the same shape as in exercise 5, without a database.
/// </summary>
public class IngredientService(IIngredientRepository repository)
{
    public Task<List<IngredientListResponse>> GetListAsync() => repository.GetListAsync();

    public async Task<Result<Guid>> CreateAsync(string name)
    {
        var created = Ingredient.Create(name);
        if (created.IsFailure)
            return Result.Failure<Guid>(created.Error);

        var existing = await repository.GetListAsync();
        if (existing.Any(x => x.Name == name))
            return Result.Failure<Guid>(new Error("Ingredients.NameExists", $"Ingredient {name} already exists."));

        repository.Add(created.Value);
        return Result.Success(created.Value.Id);
    }

    public async Task<Result> DeleteAsync(Guid id)
    {
        var ingredient = (await repository.GetListAsync()).SingleOrDefault(x => x.Id == id);
        if (ingredient is null)
            return Result.Failure(new Error("Ingredients.NotFound", "The ingredient no longer exists."));
        if (ingredient.RecipeCount > 0)
            return Result.Failure(new Error("Ingredients.IsUsed", $"{ingredient.Name} is used in recipes: {ingredient.RecipeCount}."));

        repository.Delete(id);
        return Result.Success();
    }
}
