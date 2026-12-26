using CookBook.Domain.Ingredients;

namespace Lecture07.Tests;

public class InMemoryIngredientRepository : IIngredientRepository
{
    private readonly List<IngredientListResponse> _items = [];

    public void Add(string name, int recipeCount) => _items.Add(new(Guid.NewGuid(), name, recipeCount));

    public Task<List<IngredientListResponse>> GetListAsync() => Task.FromResult(_items.OrderBy(x => x.Name).ToList());

    public void Add(Ingredient ingredient) => _items.Add(new(ingredient.Id, ingredient.Name, 0));

    public void Delete(Guid id) => _items.RemoveAll(x => x.Id == id);
}
