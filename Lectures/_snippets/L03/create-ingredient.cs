public static Result<Ingredient> Create(string name, string? description, ImageUrl? imageUrl)
{
    if (string.IsNullOrEmpty(name))
        return Result.Failure<Ingredient>(IngredientErrors.IngredientNameEmptyError());

    var id = Guid.NewGuid();
    var entity = new Ingredient(id, name, description, imageUrl);
    return Result.Success(entity);
}
