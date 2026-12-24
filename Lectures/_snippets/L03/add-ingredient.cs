public Result<Guid> AddIngredient(Guid ingredientId, IngredientAmount amount, MeasurementUnit unit)
{
    if (_ingredients.Count >= MaxIngredients)
        return Result.Failure<Guid>(RecipeErrors.RecipeMaximumNumberOfIngredientsError(Id));

    var ingredientInRecipeResult = RecipeIngredient.Create(ingredientId, Id, amount, unit);

    if (ingredientInRecipeResult.IsFailure)
        return Result.Failure<Guid>(ingredientInRecipeResult.Error);

    _ingredients.Add(ingredientInRecipeResult.Value);

    return Result.Success(ingredientInRecipeResult.Value.Id);
}
