using CookBook.Domain.Ingredients.Errors;
using CookBook.Domain.Shared;

namespace CookBook.Domain.Ingredients;

// business rules:
// - name can not be empty
public record Ingredient : EntityBase, IAggregateRoot
{
    public string Name { get; private set; }

    private Ingredient(Guid id, string name) : base(id)
    {
        Name = name;
    }

    public static Result<Ingredient> Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<Ingredient>(IngredientErrors.IngredientNameEmptyError());

        return Result.Success(new Ingredient(Guid.NewGuid(), name));
    }
}
